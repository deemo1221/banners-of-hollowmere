# Copies the game with a test hook (window.__ev runs code inside the game script; window.__onFear sees every flee). For the sims in tools/sim.
import sys
src,dst=sys.argv[1],sys.argv[2]
s=open(src).read()
e=s.rfind('</script>'); b=s.rfind('}',0,e)
s=s[:b]+'\nwindow.__ev=c=>eval(c);\n'+s[b:]
a='function startFear(h,m){'
assert s.count(a)==1
s=s.replace(a,a+'if(window.__onFear)window.__onFear(h,m);')
open(dst,'w').write(s)
