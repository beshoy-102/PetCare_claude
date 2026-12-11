// Phase 1 = GUI only. Forms/buttons marked as demo show a toast; real logic arrives in Part 2.
function pcToast(msg){
  const box=document.getElementById('toastBox');
  const el=document.createElement('div');
  el.className='toast align-items-center text-bg-success border-0 show';
  el.innerHTML='<div class="d-flex"><div class="toast-body">'+msg+'</div><button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button></div>';
  box.appendChild(el); setTimeout(()=>el.remove(),3500);
}
document.addEventListener('submit',e=>{
  const f=e.target; if(!f.hasAttribute('data-demo')) return;
  e.preventDefault(); pcToast(f.getAttribute('data-demo')||'Saved (demo - logic comes in Part 2)');
  const r=f.getAttribute('data-redirect'); if(r) setTimeout(()=>location.href=r,1200);
});
document.addEventListener('click',e=>{
  const b=e.target.closest('[data-demo-click]'); if(!b) return;
  e.preventDefault(); pcToast(b.getAttribute('data-demo-click')||'Done (demo)');
  if(b.hasAttribute('data-remove-row')) b.closest('tr')?.remove();
});
// client-side table filter: <input data-filter="#tableId">
document.addEventListener('input',e=>{
  const s=e.target.getAttribute&&e.target.getAttribute('data-filter'); if(!s) return;
  const q=e.target.value.toLowerCase();
  document.querySelectorAll(s+' tbody tr, '+s+' .filter-item').forEach(r=>{r.style.display=r.textContent.toLowerCase().includes(q)?'':'none'});
});
document.addEventListener('change',e=>{
  const sel=e.target.getAttribute&&e.target.getAttribute('data-filter-col'); if(!sel) return;
  const [tbl,col]=sel.split('@'); const q=e.target.value.toLowerCase();
  document.querySelectorAll(tbl+' tbody tr').forEach(r=>{const t=r.children[+col]?.textContent.toLowerCase()||'';r.style.display=(!q||t.includes(q))?'':'none'});
});
