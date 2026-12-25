using System;
using System.IO;
using System.Text;
using System.Reflection;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;
using Accessibility;
[assembly: AssemblyTitle("Murk · 互动桌面")]
[assembly: AssemblyProduct("Murk Desktop")]
[assembly: AssemblyVersion("1.1.0.0")]

static class Shell {
    public static readonly IntPtr Z=IntPtr.Zero;
    [DllImport("user32.dll")] internal static extern IntPtr FindWindowEx(IntPtr root,IntPtr prior,string cls,string name);
    [DllImport("user32.dll")] internal static extern IntPtr GetWindow(IntPtr h,int cmd);
    [DllImport("user32.dll")] internal static extern int GetWindowLong(IntPtr h,int idx);
    [DllImport("user32.dll")] internal static extern int SetWindowLong(IntPtr h,int idx,int val);
    [DllImport("user32.dll")] internal static extern IntPtr GetParent(IntPtr w);
    [DllImport("user32.dll")] internal static extern IntPtr SetParent(IntPtr w,IntPtr parent);
    [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr w);
    [DllImport("user32.dll",SetLastError=true)] internal static extern bool SetLayeredWindowAttributes(IntPtr w,uint key,byte alpha,uint mode);
    [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr w,IntPtr after,int x,int y,int cx,int cy,uint opt);
    [DllImport("user32.dll")] internal static extern bool GetWindowRect(IntPtr w,out R rect);
    [DllImport("user32.dll")] internal static extern bool ScreenToClient(IntPtr w,ref Point p);
    [DllImport("user32.dll")] internal static extern IntPtr WindowFromPoint(Point p);
    [DllImport("user32.dll")] internal static extern bool GetCursorPos(out Point p);
    [DllImport("user32.dll")] internal static extern short GetAsyncKeyState(int button);
    [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr w);
    [DllImport("user32.dll")] internal static extern IntPtr SendMessageTimeout(IntPtr w,uint msg,IntPtr wp,IntPtr lp,uint flags,uint ms,out IntPtr result);
    [DllImport("oleacc.dll")] static extern int AccessibleObjectFromWindow(IntPtr w,uint id,ref Guid iid,[MarshalAs(UnmanagedType.Interface)]out IAccessible obj);
    [DllImport("user32.dll")] internal static extern bool DestroyIcon(IntPtr icon);
    [StructLayout(LayoutKind.Sequential)] public struct R {public int left,top,right,bottom;}
    public static IntPtr root,view,list,background,host;
    static IAccessible icons;
    public static bool raised;
    internal static bool Locate(bool activate) {
        root=FindWindowEx(Z,Z,"Progman",null);
        if(root==Z)return false;
        view=FindWindowEx(root,Z,"SHELLDLL_DefView",null);
        background=FindWindowEx(root,Z,"WorkerW",null);
        if(activate && background==Z && view!=Z) {
            IntPtr ignore;
            SendMessageTimeout(root,0x052c,new IntPtr(13),new IntPtr(1),2,750,out ignore);
            view=FindWindowEx(root,Z,"SHELLDLL_DefView",null);
            background=FindWindowEx(root,Z,"WorkerW",null);
        }
        raised=view!=Z && background!=Z;
        host=raised?root:Z;
        if(!raised){
            IntPtr owner=Z;
            while((owner=FindWindowEx(Z,owner,"WorkerW",null))!=Z){
                IntPtr def=FindWindowEx(owner,Z,"SHELLDLL_DefView",null);
                if(def==Z)continue;
                view=def;host=FindWindowEx(Z,owner,"WorkerW",null);break;
            }
        }
        if(host==Z||view==Z)return false;
        list=FindWindowEx(view,Z,"SysListView32",null);
        icons=null;
        if(list!=Z){
            Guid iid=typeof(IAccessible).GUID;
            AccessibleObjectFromWindow(list,0xfffffffc,ref iid,out icons);
        }
        return true;
    }
    public static bool IsDesktop(IntPtr w){
        return w==list||w==view||w==root||w==host||w==background;
    }
    // Use only the desktop list's accessibility hit test; never consume or inject input.
    public static bool Blank(Point p) {
        if(icons==null)return list==Z;
        try {
            object id=icons.accHitTest(p.X,p.Y);
            return id==null || (id is int && (int)id==0);
        } catch(COMException) {return false;}
    }
    public static string Info(){
        var b=Screen.PrimaryScreen.Bounds;
        int empty=0,items=0;
        for(int x=1;x<b.Width;x+=Math.Max(20,b.Width/20))for(int y=1;y<b.Height;y+=Math.Max(20,b.Height/15)){
            if(Blank(new Point(b.Left+x,b.Top+y)))empty++;else items++;
        }
        return String.Format("screens={0}, primary={1}, host={2}, raised={3}, view={4}, list={5}, accessible={6}, empty={7}, icon={8}",
            Screen.AllScreens.Length,b,host,raised,view,list,icons!=null,empty,items);
    }
    public static void Place(IntPtr h,Rectangle b){
        if(host==Z||!IsWindow(view)||!IsWindow(host))throw new Exception("找不到 Windows 桌面层。");
        int style=GetWindowLong(h,-16);
        SetWindowLong(h,-16,(style & 0x7fffffff)|0x40000000);
        if(GetParent(h)!=host)SetParent(h,host);
        if(GetParent(h)!=host)throw new Exception("无法放到桌面图标下方。");
        int ex=GetWindowLong(h,-20)|0x08000080;
        if(raised) {
            SetWindowLong(h,-20,ex|0x80000);
            if(!SetLayeredWindowAttributes(h,0,255,2))throw new Exception("桌面图层无法显示。"+Marshal.GetLastWin32Error()+" ex="+GetWindowLong(h,-20).ToString("X"));
        }
        Point pt=b.Location;ScreenToClient(host,ref pt);
        if(!SetWindowPos(h,raised?view:Z,pt.X,pt.Y,b.Width,b.Height,0x10|0x20|0x40))
            throw new Exception("桌面尺寸设置失败。");
    }
}

sealed class Desktop : Form {
    static readonly string folder=AppDomain.CurrentDomain.BaseDirectory;
    static readonly string report=Path.Combine(folder,"source","status.txt");
    static System.Threading.EventWaitHandle showMenu;
    static System.Threading.EventWaitHandle stop;
    readonly WebView2 web=new WebView2();
    readonly Timer input=new Timer{Interval=15};
    readonly Timer check=new Timer{Interval=750};
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    readonly ToolStripMenuItem radio=new ToolStripMenuItem("环境音  ·  关闭"){Enabled=false};
    NotifyIcon tray;
    Icon icon;
    Rectangle screen;
    bool ready,hidden,manual,stopped,pressed,tracking,over,checking;
    int ticks;
    string info="";
    Point last;
    static void Status(string s){try{File.WriteAllText(report,s,Encoding.UTF8);}catch(IOException){}}
    [STAThread]
    static void Main(string[] args){
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        bool first;
        using(showMenu=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,@"Local\MurkDesktopMenu_1",out first))
        using(stop=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,@"Local\MurkDesktopStop_1")){
            if(args.Length!=0 && args[0]=="/stop"){if(!first)stop.Set();return;}
            if(!first){showMenu.Set();return;}
            Application.ThreadException+=(s,e)=>{Status(e.Exception.ToString());Application.Exit();};
            try{
                if(!Shell.Locate(true)){Status("桌面图层未就绪。");return;}
                using(var app=new Desktop())Application.Run(app);
            }catch(Exception ex){Status(ex.ToString());}
        }
    }
    protected override bool ShowWithoutActivation{get{return true;}}
    protected override CreateParams CreateParams{
        get{var cp=base.CreateParams;cp.ExStyle|=0x08000080;return cp;}
    }
    Desktop(){
        AutoScaleMode=AutoScaleMode.None;
        Text="Murk · 互动桌面";
        ShowInTaskbar=false;
        FormBorderStyle=FormBorderStyle.None;
        StartPosition=FormStartPosition.Manual;
        screen=Screen.PrimaryScreen.Bounds;
        Bounds=new Rectangle(-18000,-18000,480,320);
        BackColor=Color.FromArgb(31,71,56);
        web.Dock=DockStyle.Fill;web.DefaultBackgroundColor=BackColor;web.AllowExternalDrop=false;
        Controls.Add(web);
        Shown+=Start;
        FormClosed+=delegate{Release();};
        input.Tick+=ReadDesktop;
        check.Tick+=Update;
    }
    void Release(){
        if(stopped)return;stopped=true;
        SystemEvents.DisplaySettingsChanged-=DisplayChanged;
        input.Dispose();check.Dispose();
        if(tray!=null){tray.Visible=false;tray.Dispose();}
        if(icon!=null)icon.Dispose();
        menu.Dispose();
    }
    void Fail(Exception ex){
        if(stopped)return;
        Status(ex.ToString());
        if(tray!=null)tray.ShowBalloonTip(4000,"鱼池未能启动","请查看 source 文件夹下的 status.txt。",ToolTipIcon.Warning);
        if(!IsDisposed)BeginInvoke(new Action(Close));
    }
    void Choice(string label,string action,bool toggle){
        var button=new ToolStripMenuItem(label){CheckOnClick=toggle};
        button.Click+=delegate{Send(action);};
        menu.Items.Add(button);
    }
    void AddRadio(){
        string[] names={"关闭","轻雨","水下","夜曲"};
        string[] captions={"","  ·  Light rain","  ·  Underwater","  ·  Night song"};
        for(int i=0;i<names.Length;i++){
            int selected=i;
            var item=new ToolStripMenuItem(names[i]+captions[i]){Checked=i==0};
            item.Click+=delegate{
                if(!ready||stopped)return;
                Send(selected==0?"mute":"track "+(selected-1).ToString(CultureInfo.InvariantCulture));
                foreach(ToolStripMenuItem choice in radio.DropDownItems)choice.Checked=choice==item;
                radio.Text="环境音  ·  "+names[selected];
            };
            radio.DropDownItems.Add(item);
        }
        menu.Items.Add(radio);
    }
    void Tray(){
        using(var bmp=new Bitmap(48,48)){
            using(var g=Graphics.FromImage(bmp)){
                g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillEllipse(Brushes.Teal,1,1,46,46);
                g.DrawEllipse(Pens.LightCyan,1,1,45,45);
                g.TranslateTransform(24,24);g.RotateTransform(-28);
                g.FillPolygon(Brushes.PeachPuff,new Point[]{new Point(-8,0),new Point(-18,-10),new Point(-17,10)});
                g.FillEllipse(Brushes.Orange,-13,-9,30,18);
                g.FillEllipse(Brushes.White,2,-8,9,16);
                g.FillEllipse(Brushes.Black,10,-4,4,4);
            }
            var h=bmp.GetHicon();icon=(Icon)Icon.FromHandle(h).Clone();Shell.DestroyIcon(h);
        }
        menu.Items.Add(new ToolStripMenuItem("鱼池  ·  单击喂鱼，双击跃水"){Enabled=false});
        menu.Items.Add(new ToolStripSeparator());
        Choice("月色与流萤","night",true);Choice("细雨","rain",true);
        Choice("请小龟出场","turtle",false);Choice("放出气泡","jar",false);Choice("戳破气泡","pop",false);
        menu.Items.Add(new ToolStripSeparator());
        AddRadio();
        var pause=new ToolStripMenuItem("暂停动画"){CheckOnClick=true};
        pause.Click+=delegate{manual=pause.Checked;SetSleep();};
        menu.Items.Add(pause);
        menu.Items.Add("退出，恢复原壁纸",null,delegate{Close();});
        tray=new NotifyIcon {Icon=icon,Text="Murk 互动鱼池  ·  右键设置",ContextMenuStrip=menu,Visible=true};
        tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)OpenMenu();};
    }
    void OpenMenu(){menu.Show(Cursor.Position);}
    async void Start(object sender,EventArgs e){
        try{
            Tray();check.Start();
            info=Shell.Info();Status(info+"\r\nStarting");
            string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MurkDesktop","WebView2");
            var environment=await CoreWebView2Environment.CreateAsync(null,path,new CoreWebView2EnvironmentOptions("--autoplay-policy=no-user-gesture-required"));
            if(stopped)return;
            await web.EnsureCoreWebView2Async(environment);
            if(stopped)return;
            var core=web.CoreWebView2;
            core.Settings.AreBrowserAcceleratorKeysEnabled=false;
            core.Settings.AreDefaultContextMenusEnabled=false;
            core.Settings.AreDevToolsEnabled=false;
            core.Settings.IsStatusBarEnabled=false;
            core.Settings.IsZoomControlEnabled=false;
            core.Settings.AreHostObjectsAllowed=false;
            core.Settings.IsPasswordAutosaveEnabled=false;
            core.Settings.IsGeneralAutofillEnabled=false;

            core.NewWindowRequested+=(s,v)=>v.Handled=true;
            core.PermissionRequested+=(s,v)=>v.State=CoreWebView2PermissionState.Deny;
            core.ProcessFailed+=(s,v)=>{if(v.ProcessFailedKind==CoreWebView2ProcessFailedKind.BrowserProcessExited||v.ProcessFailedKind==CoreWebView2ProcessFailedKind.RenderProcessExited)Fail(new Exception(v.ProcessFailedKind.ToString()));};
            core.NavigationCompleted+=Started;
            using(var reader=new StreamReader(typeof(Desktop).Assembly.GetManifestResourceStream("pond.html"),Encoding.UTF8))core.NavigateToString(reader.ReadToEnd());
        }catch(Exception ex){Fail(ex);}
    }
    async void Started(object sender,CoreWebView2NavigationCompletedEventArgs e){
        try{
            if(stopped)return;
            if(!e.IsSuccess)throw new Exception(e.WebErrorStatus.ToString());
            var core=web.CoreWebView2;
            var ok=await core.ExecuteScriptAsync("typeof desktopMessage==='function' && fishes.length===4");
            if(ok!="true")throw new Exception("鱼池页面初始化失败。");
            if(stopped)return;
            core.NavigationStarting+=(s,v)=>v.Cancel=true;
            Shell.Place(Handle,screen);
            SystemEvents.DisplaySettingsChanged+=DisplayChanged;
            ready=true;radio.Enabled=true;input.Start();ticks=0;
            info+="\r\nWindow="+Handle+", parent="+Shell.GetParent(Handle)+", above="+Shell.GetWindow(Handle,3)+", below="+Shell.GetWindow(Handle,2);
            Status(info+"\r\nAttached");
        }catch(Exception ex){Fail(ex);}
    }
    void DisplayChanged(object s,EventArgs e){
        if(stopped||!IsHandleCreated)return;
        BeginInvoke(new Action(delegate{
            if(!Shell.Locate(false)){Close();return;}
            screen=Screen.PrimaryScreen.Bounds;Shell.Place(Handle,screen);
        }));
    }
    void Send(string action){
        if(ready&&!stopped)web.CoreWebView2.PostWebMessageAsString(action);
    }
    void Pointer(string verb,Point p){
        Send(String.Format(CultureInfo.InvariantCulture,"{0} {1:F6} {2:F6}",verb,
            (double)(p.X-screen.X)/screen.Width,(double)(p.Y-screen.Y)/screen.Height));
    }
    void LeaveDesktop(){
        if(tracking)Send("cancel");
        tracking=false;over=false;
    }
    void ReadDesktop(object sender,EventArgs ev){
        if(!ready||manual||hidden||stopped)return;
        Point p;
        if(!Shell.GetCursorPos(out p)||!screen.Contains(p)||!Shell.IsDesktop(Shell.WindowFromPoint(p))){LeaveDesktop();return;}
        bool down=(Shell.GetAsyncKeyState(1)&0x8000)!=0;
        if(!over){last=p;over=true;pressed=false;}
        if(!pressed&&down){
            tracking=Shell.Blank(p);
            if(tracking)Pointer("down",p);
        }
        if(p!=last&&(!pressed||tracking))Pointer("move",p);
        if(pressed&&!down&&tracking){
            if(Shell.Blank(p))Pointer("up",p);else Send("cancel");
            tracking=false;
        }
        pressed=down;last=p;
    }
    void SetSleep(){
        bool want=manual||hidden;
        if(want){LeaveDesktop();input.Stop();}else input.Start();
        Send(want?"sleep":"resume");
    }
    async void Update(object sender,EventArgs e){
        if(stopped||checking)return;
        checking=true;
        try{
            if(stop.WaitOne(0)){Close();return;}
            if(showMenu.WaitOne(0))OpenMenu();
            ticks++;
            if(!ready){if(ticks>45)throw new Exception("WebView2 启动超时");return;}
            if(!Shell.IsWindow(Shell.host)||!Shell.IsWindow(Shell.view)){Close();return;}
            if(ticks==2||ticks==6){
                var state=await web.CoreWebView2.ExecuteScriptAsync("({frames:frameCount,width:W,height:H,ratio:devicePixelRatio,webgl:!!water.getContext('webgl'),fish:fishes.length})");
                if(stopped)return;
                info+="\r\n"+state;
                Status(info);
            }
            if(ticks<7)return;
            IntPtr fg=Shell.GetForegroundWindow();
            Shell.R r;var area=Screen.PrimaryScreen.WorkingArea;
            bool covered=fg!=IntPtr.Zero&&!Shell.IsDesktop(fg)&&!Shell.IsIconic(fg)&&Shell.GetWindowRect(fg,out r)
                && r.left<=area.Left+3&&r.top<=area.Top+3&&r.right>=area.Right-3&&r.bottom>=area.Bottom-3;
            if(covered!=hidden){hidden=covered;SetSleep();}
        }catch(Exception ex){Fail(ex);}
        finally{checking=false;}
    }
}
