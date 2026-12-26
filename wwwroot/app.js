const $ = id => document.getElementById(id);
const fmt = n => new Intl.NumberFormat('en-ZA',{style:'currency',currency:'ZAR'}).format(n);
async function api(url, body) {
  const response = await fetch(url,{method:body?'POST':'GET',headers:{'Content-Type':'application/json'},body:body?JSON.stringify(body):undefined});
  const data = await response.json();
  if(!response.ok) throw new Error(data.message || 'Something went wrong.');
  return data;
}
function toast(message){const el=$('toast');el.textContent=message;el.classList.add('show');setTimeout(()=>el.classList.remove('show'),3600)}
function render(s){
  $('balance').textContent=fmt(s.balance);$('miniBalance').textContent=fmt(s.balance);
  const host=$('transactions');
  if(!s.transactions.length){host.innerHTML='<div class="empty">No transactions yet. Your activity will appear here.</div>';return}
  host.innerHTML=s.transactions.map(t=>`<div class="transaction"><div><div class="tx-name">${t.type} ${t.type==='Withdrawal'?'· '+t.receiptNo:''}</div><div class="tx-date">${new Date(t.date).toLocaleString('en-ZA')}</div></div><div class="tx-amount ${t.type.toLowerCase()}">${t.type==='Deposit'?'+':'−'}${fmt(t.amount)}</div><div class="tx-status">${t.type==='Withdrawal'?'Receipt issued · counter collection':'Recorded'}</div></div>`).join('');
}
async function refresh(){const s=await api('/api/state');render(s)}
$('withdrawBtn').onclick=async()=>{
 try{const amount=Number($('withdrawAmount').value);const data=await api('/api/withdraw',{amount});render(data.state);const r=data.receipt;$('rNumber').textContent=r.receiptNo;$('rDate').textContent=new Date(r.date).toLocaleString('en-ZA');$('rAmount').textContent=fmt(r.amount);$('rNotes').textContent=r.notes;$('receiptModal').classList.remove('hidden');$('withdrawAmount').value='';}
 catch(e){toast(e.message)}
};
$('depositBtn').onclick=async()=>{
 try{const amount=Number($('depositAmount').value);const data=await api('/api/deposit',{amount});render(data.state);$('depositAmount').value='';toast(data.message)}
 catch(e){toast(e.message)}
};
$('checkBtn').onclick=async()=>{try{await refresh();toast('Your latest balance is '+$('balance').textContent+'.')}catch(e){toast(e.message)}};
$('refreshBtn').onclick=async()=>{try{await refresh();toast('Transactions refreshed.')}catch(e){toast(e.message)}};
$('resetBtn').onclick=async()=>{if(!confirm('Reset the demo balance to R5,000 and clear transaction history?'))return;try{const d=await api('/api/reset');render(d.state);toast(d.message)}catch(e){toast(e.message)}};
$('closeReceipt').onclick=()=>$('receiptModal').classList.add('hidden');
$('receiptModal').onclick=e=>{if(e.target===$('receiptModal'))$('receiptModal').classList.add('hidden')};
document.querySelectorAll('[data-amount]').forEach(b=>b.onclick=()=>{$('withdrawAmount').value=b.dataset.amount});
refresh().catch(e=>toast(e.message));