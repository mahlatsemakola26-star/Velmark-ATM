using System.Globalization;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5097");
var app = builder.Build();

var dataPath = Path.Combine(app.Environment.ContentRootPath, "atm-data.json");
var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
var gate = new SemaphoreSlim(1, 1);

var state = await LoadStateAsync();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/state", async () =>
{
    await gate.WaitAsync();
    try { return Results.Ok(ToView(state)); }
    finally { gate.Release(); }
});

app.MapPost("/api/deposit", async (DepositRequest request) =>
{
    if (request.Amount <= 0 || request.Amount > 100000)
        return Results.BadRequest(new { message = "Enter a deposit amount between R1 and R100,000." });

    await gate.WaitAsync();
    try
    {
        state.Balance = Math.Round(state.Balance + request.Amount, 2);
        var tx = new Transaction(Guid.NewGuid().ToString("N"), DateTime.Now, "Deposit",
            request.Amount, "Deposit successful", "—", false);
        state.Transactions.Insert(0, tx);
        await SaveStateAsync();
        return Results.Ok(new { message = $"Deposit of {Money(request.Amount)} recorded successfully.", state = ToView(state) });
    }
    finally { gate.Release(); }
});

app.MapPost("/api/withdraw", async (WithdrawRequest request) =>
{
    if (request.Amount <= 0 || request.Amount > 2000)
        return Results.BadRequest(new { message = "The maximum withdrawal limit is R2,000 per transaction. Please enter an amount within the limit." });

    await gate.WaitAsync();
    try
    {
        if (request.Amount > state.Balance)
            return Results.BadRequest(new { message = "Insufficient funds. Your available balance is " + Money(state.Balance) + "." });

        var notes = new[] { 200, 100, 50, 20 };
        var remaining = (int)Math.Round(request.Amount);
        var breakdown = new Dictionary<string, int>();
        foreach (var note in notes)
        {
            var count = remaining / note;
            if (count > 0) breakdown[$"R{note}"] = count;
            remaining %= note;
        }

        if (remaining != 0 || Math.Abs(request.Amount - Math.Round(request.Amount)) > 0.001m)
            return Results.BadRequest(new { message = "Notes requested unavailable. This ATM issues R200, R100, R50 and R20 notes only. It does not issue R10 notes or coins. Please enter an amount that can be made using the available notes." });

        state.Balance = Math.Round(state.Balance - request.Amount, 2);
        var receiptNo = "ATM-" + DateTime.Now.ToString("yyMMdd-HHmmss") + "-" + Random.Shared.Next(100, 999);
        var breakdownText = string.Join(", ", breakdown.Select(x => $"{x.Value} × {x.Key}"));
        var tx = new Transaction(receiptNo, DateTime.Now, "Withdrawal", request.Amount,
            "Approved — collect cash at the store/counter using this receipt", breakdownText, true);
        state.Transactions.Insert(0, tx);
        await SaveStateAsync();
        return Results.Ok(new { message = "Withdrawal approved. The ATM does not dispense or hold cash. Take your receipt to the store/counter to collect your cash.", receipt = tx, state = ToView(state) });
    }
    finally { gate.Release(); }
});

app.MapPost("/api/reset", async () =>
{
    await gate.WaitAsync();
    try
    {
        state = new BankState();
        await SaveStateAsync();
        return Results.Ok(new { message = "Demo account reset to R5,000.00.", state = ToView(state) });
    }
    finally { gate.Release(); }
});

app.Run();

async Task<BankState> LoadStateAsync()
{
    try
    {
        if (File.Exists(dataPath))
            return JsonSerializer.Deserialize<BankState>(await File.ReadAllTextAsync(dataPath)) ?? new BankState();
    }
    catch { }
    return new BankState();
}
async Task SaveStateAsync() =>
    await File.WriteAllTextAsync(dataPath, JsonSerializer.Serialize(state, jsonOptions));
static string Money(decimal amount) => amount.ToString("C2", CultureInfo.GetCultureInfo("en-ZA"));
static object ToView(BankState s) => new
{
    balance = s.Balance,
    availableNotes = new[] { new { value = 200, label = "R200" }, new { value = 100, label = "R100" }, new { value = 50, label = "R50" }, new { value = 20, label = "R20" } },
    transactions = s.Transactions.Take(12)
};
record DepositRequest(decimal Amount);
record WithdrawRequest(decimal Amount);
record Transaction(string ReceiptNo, DateTime Date, string Type, decimal Amount, string Status, string Notes, bool CollectAtCounter);
class BankState
{
    public decimal Balance { get; set; } = 5000m;
    public List<Transaction> Transactions { get; set; } = new();
}
