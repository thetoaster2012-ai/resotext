//resotext page editor

char[] page=[..Enumerable.Repeat(' ',32*16)];
byte[] color=[..Enumerable.Repeat((byte)0,32*16)];
Dictionary<byte,ConsoleColor> colors=new()
{
    [0x00]=ConsoleColor.Black,
    [0x01]=ConsoleColor.Red,
    [0x02]=ConsoleColor.Green,
    [0x03]=ConsoleColor.Yellow,
    [0x04]=ConsoleColor.Blue,
    [0x05]=ConsoleColor.Magenta,
    [0x06]=ConsoleColor.Cyan,
    [0x07]=ConsoleColor.White
};
Console.Clear();
ConsoleKey key=ConsoleKey.None;
ConsoleKeyInfo keyi=new('\0',ConsoleKey.None,false,false,false);
byte selcolor=7;
int selx=0;
int sely=0;
byte path;
byte lastcolor=8; //one more than 7
char[] special=[.."¡¢£¤¥¦§¨©ª«¬Ó®¯°±²³´µ¶·¸¹º»¼½¾¿ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÔ ÕÖ×ØÙÚÛÜÝÞßàáâãäåæçèéêëìíîïðñòóôõö÷øùúûüýþÿ "];
byte chrpg=0;
while(true)
{
    if(key>=ConsoleKey.F1&&key<=ConsoleKey.F8&&keyi.Modifiers.HasFlag(ConsoleModifiers.Shift))
    {
        page[selx+sely*32]=special[(int)key-112+chrpg*8];
        color[selx+sely*32]=selcolor;
        selx++;
        if(selx>31)
        {
            selx=0;
            sely=Math.Min(sely+1,15);
        }
    }
    else if(key>=ConsoleKey.F1&&key<=ConsoleKey.F8)
    {
        selcolor=(byte)(key-ConsoleKey.F1);
    }
    else if(keyi.KeyChar>=32&&keyi.KeyChar<=126)
    {
        page[selx+sely*32]=keyi.KeyChar;
        color[selx+sely*32]=selcolor;
        selx++;
        if(selx>31)
        {
            selx=0;
            sely=Math.Min(sely+1,15);
        }
    }
    switch (key)
    {
        case ConsoleKey.UpArrow:
            sely--;
            break;
        case ConsoleKey.DownArrow:
            sely++;
            break;
        case ConsoleKey.LeftArrow:
            if(keyi.Modifiers.HasFlag(ConsoleModifiers.Shift))
            {
                chrpg=(byte)Math.Max(0,chrpg-1);
            }
            else
            {
                selx--;
            }
            break;
        case ConsoleKey.RightArrow:
            if(keyi.Modifiers.HasFlag(ConsoleModifiers.Shift))
            {
                chrpg=(byte)Math.Min(11,chrpg+1);
            }
            else
            {
                selx++;
            }
            break;
        case ConsoleKey.Enter:
            selx=0;
            sely=Math.Min(sely+1,15);
            break;
        case ConsoleKey.Backspace:
            selx--;
            if(selx<0)
            {
                selx=31;
                sely=Math.Max(0,sely-1);
            }
            page[selx+sely*32]=' ';
            color[selx+sely*32]=0;
            break;
        default:
            break;
    } //i should probably do the calculations first yeah
    //what am i saying rin penrose doent know c#
    //is he (me) stupid?
    if(key==ConsoleKey.X&&keyi.Modifiers.HasFlag(ConsoleModifiers.Control))
    {
        page=[..Enumerable.Repeat(' ',32*16)];
        color=[..Enumerable.Repeat((byte)0,32*16)];
    }
    Console.ForegroundColor=ConsoleColor.White;
    if(key==ConsoleKey.S&&keyi.Modifiers.HasFlag(ConsoleModifiers.Control))
    {
        Console.Clear();
        Console.WriteLine("page number (or exit)");
        path=255;
        string uin=Console.ReadLine();
        if(uin!="exit")
        {
            _=byte.TryParse(uin,out path);
            List<byte> constructed=[0x02,path];
            lastcolor=8;
            for(int i=0;i<32*16;i++)
            {
                if(color[i]!=lastcolor)
                {
                    constructed.Add((byte)(color[i]+16));
                }
                constructed.Add((byte)page[i]);
                lastcolor=color[i];
            }
            constructed.Add(0x03);
            File.WriteAllBytes("pages/"+path+".rtx", [..constructed]);
        }
        Console.Clear();
    }
    if(key==ConsoleKey.O&&keyi.Modifiers.HasFlag(ConsoleModifiers.Control))
    {
        Console.Clear();
        Console.WriteLine("page number (or exit)");
        string uin=Console.ReadLine();
        if(uin!="exit"&&byte.TryParse(uin,out path))
        {
            byte[] loaded=File.ReadAllBytes("pages/"+path+".rtx");
            int pos=0;
            if(loaded[pos++]==0x02)
            {
                byte chrpgnum=loaded[pos++];
                int cell=0;
                byte loadcolor=0;
                while(pos<loaded.Length&&loaded[pos]!=0x03&&cell<32*16)
                {
                    if(loaded[pos]>=0x10&&loaded[pos]<=0x17)
                    {
                        loadcolor=(byte)(loaded[pos++]-0x10);
                    }
                    page[cell]=(char)loaded[pos++];
                    color[cell]=loadcolor;
                    cell++;
                }
                chrpg=0;
            }
        }
        Console.Clear();
    }
    selx=Math.Max(0,Math.Min(selx,31));
    sely=Math.Max(0,Math.Min(sely,15));

    Console.ForegroundColor=colors[selcolor]; //i think it makes it obvious that the color is selected
    //dear god that sounded like an OG petit computer era japanese translation
    Console.SetCursorPosition(0,0);
    Console.WriteLine("rtx editor");
    Boxes.Box(0,1,35,19,'#');
    Console.SetCursorPosition(0,21);
    for(int i=0;i<8;i++)
    {
        Console.Write("["+special[i+chrpg*8]+"] ");
    }
    for(int y=0;y<16;y++)
    {
        for(int x=0;x<32;x++)
        {
            Console.SetCursorPosition(x+2,y+3);
            Console.ForegroundColor=colors[color[x+y*32]];
            Console.Write(page[x+y*32]);
        }
    }
    Console.SetCursorPosition(selx+2,sely+3); //visuals, i guess
    keyi=Console.ReadKey(false);
    key=keyi.Key;
}

//drawbox.cs
public static class Boxes
{
    public static void Box(int x,int y,int w,int h,char chr)
    {   
        for(int xi=x;xi<=x+w;xi++)
        {
            Console.SetCursorPosition(xi,y);
            Console.Write(chr);
            Console.SetCursorPosition(xi,y+h);
            Console.Write(chr);
        }
        for(int yi=y;yi<=y+h;yi++)
        {
            Console.SetCursorPosition(x,yi);
            Console.Write(chr);
            Console.SetCursorPosition(x+w,yi);
            Console.Write(chr);
        }
        return;
    }
    public static void Boxad(int x,int y,int w,int h,char hor,char ver,char tl,char tr,char bl,char br,char bg)
    {   
        for(int xi=x;xi<=x+w;xi++)
        {
            for(int yi=y;yi<=y+h;yi++)
            {
                Console.SetCursorPosition(xi,yi);
                Console.Write(bg);
            }
            Console.SetCursorPosition(xi,y);
            Console.Write(hor);
            Console.SetCursorPosition(xi,y+h);
            Console.Write(hor);
        }
        for(int yi=y;yi<=y+h;yi++)
        {
            Console.SetCursorPosition(x,yi);
            Console.Write(ver);
            Console.SetCursorPosition(x+w,yi);
            Console.Write(ver);
        }
        Console.SetCursorPosition(x,y);
        Console.Write(tl);
        Console.SetCursorPosition(x+w,y);
        Console.Write(tr);
        Console.SetCursorPosition(x,y+h);
        Console.Write(bl);
        Console.SetCursorPosition(x+w,y+h);
        Console.Write(br);
        return;
    }
}