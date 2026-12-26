# Ensambla UN atlas con las láminas ya generadas del Lote 5 (02_SALIDA_LOTE5_NITIDO). Lo que no tiene lámina queda como está.
# Usa el mismo motor y escudo de alfa que ensamblar_lote4.ps1. Las tarjetas de store.png se llevan también a los
# atlas que el juego carga de verdad: res_store (store_tower_pic_Na/b) y towerChoose (twch_tower_pic_N[_dk], twch_tN).
param([Parameter(Mandatory=$true)][string]$Atlas, [string]$Salida='C:\Dev\DemonDefence\REM_AUTO\03_ENSAMBLADO_LOTE5')
$ErrorActionPreference='Stop'; $raiz='C:\Dev\DemonDefence\REM_AUTO'; $lam="$raiz\02_SALIDA_LOTE5_NITIDO"; New-Item -ItemType Directory -Force $Salida | Out-Null
$cs=[regex]::Match([IO.File]::ReadAllText("$raiz\ensamblar_lote4.ps1"),'(?s)TypeDefinition @"\r?\n(.*?)\r?\n"@').Groups[1].Value
$cs=$cs+@"

public static class Ayuda5 {
    // Caja (alfa > 80) dentro del recuadro del plist.
    public static int[] Caja(Img a,int x,int y,int w,int h){ int x1=99999,y1=99999,x2=-1,y2=-1; for(int v=y;v<Math.Min(a.H,y+h);v++)for(int u=x;u<Math.Min(a.W,x+w);u++) if(a.P[(v*a.W+u)*4+3]>80){ x1=Math.Min(x1,u);x2=Math.Max(x2,u);y1=Math.Min(y1,v);y2=Math.Max(y2,v);} return new[]{x1,y1,x2-x1+1,y2-y1+1}; }
    static double L(Img a,double x,double y,int c){ int u=Math.Max(0,Math.Min(a.W-2,(int)Math.Floor(x))),v=Math.Max(0,Math.Min(a.H-2,(int)Math.Floor(y))); double fx=Math.Max(0,Math.Min(1,x-u)),fy=Math.Max(0,Math.Min(1,y-v)); int i=(v*a.W+u)*4+c,j=i+a.W*4; return (a.P[i]*(1-fx)+a.P[i+4]*fx)*(1-fy)+(a.P[j]*(1-fx)+a.P[j+4]*fx)*fy; }
    static double Error(Img c,int[] k,Img t,int[] q,double e,double cx,double cy,int paso){ double s=0; int n=0; for(int y=0;y<q[3];y+=paso)for(int x=0;x<q[2];x+=paso){ int i=((q[1]+y)*t.W+q[0]+x)*4; if(t.P[i+3]<250) continue; double u=k[0]+cx+(x-q[2]/2.0)/e, v=k[1]+cy+(y-q[3]/2.0)/e; for(int z=0;z<3;z++) s+=Math.Abs(L(c,u,v,z)-t.P[i+z]); n+=3; } return s/n; }
    // Escala y centro con los que el icono redondo original sale de la tarjeta original: {escala, cx, cy, error medio}.
    public static double[] Registrar(Img c,int[] k,Img t,int[] q){ double me=0,mx=0,my=0,b=1e9; for(double e=0.55;e<=1.0;e+=0.015) for(double x=-24;x<=24;x+=8) for(double y=-24;y<=24;y+=8){ double r=Error(c,k,t,q,e,k[2]/2.0+x,k[3]/2.0+y,14); if(r<b){b=r;me=e;mx=k[2]/2.0+x;my=k[3]/2.0+y;} }
        double pe=0.008,pd=4; for(int it=0;it<9;it++){ double e0=me,x0=mx,y0=my; b=1e9; for(int a=-1;a<=1;a++)for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++){ double r=Error(c,k,t,q,e0+a*pe,x0+x*pd,y0+y*pd,5); if(r<b){b=r;me=e0+a*pe;mx=x0+x*pd;my=y0+y*pd;} } if(me==e0&&mx==x0&&my==y0){pe/=2;pd/=2;} } return new[]{me,mx,my,b}; }
    // Ajuste fino: escala y desplazamiento que mejor casan la silueta de la lámina con la original. Devuelve la lámina recolocada.
    public static string Nota;
    public static Img Ajustar(Img g,Img a,bool grid,int cell,int X,int Y,int w,int h){
        int tam=grid?512:1024,pad=grid?28:40; double sc=Math.Min((tam-2.0*pad)/w,(tam-2.0*pad)/h)*g.W/1024.0, cx=((grid?cell%2*512:0)+tam/2.0)*g.W/1024.0, cy=((grid?cell/2*512:0)+tam/2.0)*g.W/1024.0; int T=(int)(tam*g.W/1024.0), gx0=(int)(cx-T/2.0), gy0=(int)(cy-T/2.0), paso=Math.Max(1,Math.Min(w,h)/110);
        var on=new System.Collections.Generic.List<double[]>(); for(int y=-16;y<h+16;y+=paso)for(int x=-16;x<w+16;x+=paso){ int ax=X+x,ay=Y+y; bool o=x>=0&&y>=0&&x<w&&y<h&&a.P[(ay*a.W+ax)*4+3]>=128; on.Add(new[]{x+0.5-w/2.0,y+0.5-h/2.0,o?1:0}); }
        Func<double,double,double,double> F=(e,dx,dy)=>{ int i=0,u=0; foreach(var p in on){ int gx=(int)(cx+(p[0]+dx)*sc*e),gy=(int)(cy+(p[1]+dy)*sc*e); bool m=false; if(gx>=gx0&&gy>=gy0&&gx<gx0+T&&gy<gy0+T){ int k=(gy*g.W+gx)*4; double b=g.P[k]-38,q=g.P[k+1]-32,z=g.P[k+2]-28; m=b*b+q*q+z*z>22*22; } bool o=p[2]>0; if(o&&m)i++; if(o||m)u++; } return (double)i/Math.Max(1,u); };
        double me=1,mx=0,my=0,v0=F(1,0,0),b0=v0; for(double e=0.88;e<=1.141;e+=0.04)for(int x=-15;x<=15;x+=5)for(int y=-15;y<=15;y+=5){ double v=F(e,x,y); if(v>b0){b0=v;me=e;mx=x;my=y;} }
        double pe=0.02,pd=3; for(int it=0;it<14;it++){ double e0=me,x0=mx,y0=my; for(int i=-1;i<=1;i++)for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++){ double v=F(e0+i*pe,x0+x*pd,y0+y*pd); if(v>b0+1e-6){b0=v;me=e0+i*pe;mx=x0+x*pd;my=y0+y*pd;} } if(me==e0&&mx==x0&&my==y0){pe/=2;pd/=2;} }
        Nota=string.Format("ajuste x{0:0.000} ({1:0.0},{2:0.0}) IoU {3:0.000}->{4:0.000}",me,mx,my,v0,b0); if(b0<v0+0.004) return g;
        var s=new Img{W=g.W,H=g.H,P=(byte[])g.P.Clone()}; for(int y=0;y<T;y++)for(int x=0;x<T;x++){ int i=((gy0+y)*g.W+gx0+x)*4; double gx=cx+(gx0+x+0.5-cx+mx*sc)*me-0.5, gy=cy+(gy0+y+0.5-cy+my*sc)*me-0.5; if(gx<gx0||gy<gy0||gx>gx0+T-1||gy>gy0+T-1){ s.P[i]=38;s.P[i+1]=32;s.P[i+2]=28; } else for(int z=0;z<3;z++) s.P[i+z]=(byte)(L(g,gx,gy,z)+0.5); } return s; }
    // Lámina para el icono: la misma ilustración de la tarjeta, encuadrada como el icono original.
    public static Img Icono(Img g,int cw,int ch,double[] m,int w,int h){ var s=new Img{W=2048,H=2048,P=new byte[2048*2048*4]}; double sc=Math.Min(944.0/w,944.0/h)*2, gc=Math.Min(944.0/cw,944.0/ch)*g.W/1024.0; for(int y=0;y<2048;y++)for(int x=0;x<2048;x++){ double u=(x+0.5-1024)/sc/m[0]+m[1], v=(y+0.5-1024)/sc/m[0]+m[2]; double gx=g.W/2.0+(u-cw/2.0)*gc-0.5, gy=g.H/2.0+(v-ch/2.0)*gc-0.5; int i=(y*2048+x)*4; for(int z=0;z<3;z++) s.P[i+z]=(byte)(L(g,gx,gy,z)+0.5); s.P[i+3]=255; } return s; }
}
"@
Add-Type -ReferencedAssemblies 'System.Drawing' -TypeDefinition $cs
$lay=Get-Content "$raiz\lote5_layout.json" -Raw -Encoding UTF8|ConvertFrom-Json
$orig='C:\Dev\DemonDefence\RESPALDO_TEXTURAS_LOTE345'; $base=if($Atlas -in 'res_store','towerChoose'){ "$raiz\04_LISTO_SIN_PERDIDA\$Atlas.png" } else { "$orig\$Atlas.png" }
$a=New-Object Atlas4 $base; $res=@()
function Get-Lamina($f){ $p="$lam\"+($f -replace '\.png$','.png'); if(Test-Path $p){ $p } }
if($Atlas -notin 'res_store','towerChoose'){
  foreach($e in $lay|?{$_.Atlas -eq "$Atlas.png"}){ $p=Get-Lamina $e.File; if(-not $p){continue}; $gBase=[Atlas4]::Leer($p); foreach($it in $e.Items){ if($it.Id -eq 'res_gameStart_s5'){ "GO!: se conserva la original (su halo translúcido no casa con la lámina)"; continue }; $cel=[int]$it.Cell; $g=$gBase; if($it.Id -eq 'res_lb_g2_c2'){ $g=[Atlas4]::Leer((Get-Lamina 'L5_res_lb_g1.png')); $cel=3 } <# su lámina trae otra pose; g1_c3 es el fotograma gemelo #>; $gr=$e.Type -eq 'grid_2x2'; $gj=if([int]$it.W*[int]$it.H -gt 30000){ [Ayuda5]::Ajustar($g,$a.O,$gr,$cel,[int]$it.X,[int]$it.Y,[int]$it.W,[int]$it.H); "$($it.Id) $([Ayuda5]::Nota)" }else{ $g }; if($gj -is [array]){ $gj[1]; $gj=$gj[0] }; $res+=$a.Pieza($gj,$it.Id,($e.Type -eq 'grid_2x2'),$cel,[int]$it.X,[int]$it.Y,[int]$it.W,[int]$it.H,16,$false) } }
} else {
  function Get-Frames($n){ $t=[Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes("C:\Dev\DemonDefence\DemonDefencePC\Content\GameImages\$n.xnb")); $h=@{}; [regex]::Matches($t,'<key>([^<]+\.png)</key>\s*<dict>\s*<key>frame</key>\s*<string>\{\{(\d+),(\d+)\},\{(\d+),(\d+)\}\}</string>.*?<key>rotated</key>\s*<(true|false)/>','Singleline')|%{ $g=$_.Groups; $q=$g[6].Value -eq 'true'; $w=[int]$g[4].Value;$k=[int]$g[5].Value; $h[$g[1].Value]=@([int]$g[2].Value,[int]$g[3].Value,$(if($q){$k}else{$w}),$(if($q){$w}else{$k}),$q) }; $h }
  $fs=Get-Frames 'store'; $fd=Get-Frames $Atlas; $os=[Atlas4]::Leer("$orig\store.png")
  foreach($n in 0..10){ foreach($v in 'a','b'){ $f=$fs["store_tower_pic_$n$v.png"]; $k=[Ayuda5]::Caja($os,$f[0]*4,$f[1]*4,$f[2]*4,$f[3]*4)
    $e=$lay|?{ $_.Atlas -eq 'store.png' -and $_.Items.Count -eq 1 -and [Math]::Abs($_.Items[0].X-$k[0]) -le 6 -and [Math]::Abs($_.Items[0].Y-$k[1]) -le 6 }|Select-Object -First 1; $p=if($e){Get-Lamina $e.File}; if(-not $p){ "sin lamina: $n$v"; continue }; $g=[Atlas4]::Leer($p)
    $dn=if($Atlas -eq 'res_store'){@("store_tower_pic_$n$v.png")}elseif($v -eq 'a'){@("twch_tower_pic_${n}_dk.png")}else{@("twch_tower_pic_$n.png","twch_t$n.png")}
    foreach($nom in $dn){ $q=$fd[$nom]; if(-not $q){ "sin destino: $nom"; continue }; if($q[4]){ "girado: $nom"; continue }; $c=[Ayuda5]::Caja($a.O,$q[0]*4,$q[1]*4,$q[2]*4,$q[3]*4); $m=[Ayuda5]::Registrar($os,$k,$a.O,$c); "{0,-24} {1}x{2} escala {3:0.000} centro {4:0},{5:0} diferencia {6:0.0}" -f $nom,$c[2],$c[3],$m[0],$m[1],$m[2],$m[3]
      $u=[Ayuda5]::Icono($g,$k[2],$k[3],$m,$c[2],$c[3]); $res+=$a.Pieza($u,$nom,$false,0,$c[0],$c[1],$c[2],$c[3],16,$false) } } }
}
"tapados $($a.TaparAgujeros())"; $a.Guardar("$Salida\$Atlas.png"); "{0} {1}x{2} piezas {3} perforados {4} fuera {5}" -f $Atlas,$a.O.W,$a.O.H,$res.Count,$a.Perforados(),$a.Fuera()
$res | % { "{0,-26} px {1} recortados {2} firme {3} relleno {4} IoU {5:0.000} dx {6:0.0} dy {7:0.0}" -f $_.Id,$_.Pixeles,$_.Recortados,$_.Firme,$_.Relleno,$_.IoU,$_.Dx,$_.Dy }
