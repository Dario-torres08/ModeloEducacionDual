(function(){
  const root = document.documentElement;
  const btn = document.getElementById('themeToggle');
  function setTheme(theme){
    if(theme === 'dark') root.setAttribute('data-theme','dark');
    else root.removeAttribute('data-theme');
    try{ localStorage.setItem('tnm-theme', theme); }catch(e){}
  }
  function initTheme(){
    let saved = null;
    try{ saved = localStorage.getItem('tnm-theme'); }catch(e){}
    if(saved === 'dark') return setTheme('dark');
    if(saved === 'light') return setTheme('light');
    // default: light
  }
  if(btn){
    btn.addEventListener('click', ()=>{
      const isDark = root.getAttribute('data-theme') === 'dark';
      setTheme(isDark ? 'light' : 'dark');
    });
  }

  initTheme();
})();

