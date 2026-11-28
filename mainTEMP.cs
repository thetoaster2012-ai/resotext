//absolute SLOP

using System.Net;

const int port=1336;

byte[] packet=new byte[16];
int path=0;
int pos=0;
byte[] current=File.ReadAllBytes("pages/0.rtx");

HttpListener server=new();
server.Prefixes.Add("http://*:1336/");
server.Start();

Console.WriteLine("Listening on port "+port);

_ = Task.Run(async () =>
{
    while(server.IsListening)
    {
        HttpListenerContext ctx;
        try
        {
            ctx=await server.GetContextAsync();
        }
        catch(HttpListenerException)
        {
            break;
        }

        try
        {
            if(ctx.Request.HttpMethod=="GET")
            {
                byte[] response;
                lock(packet)
                {
                    response=[..packet];
                }
                ctx.Response.ContentType="application/octet-stream";
                ctx.Response.ContentLength64=response.Length;
                await ctx.Response.OutputStream.WriteAsync(response);
            }
            else
            {
                ctx.Response.StatusCode=405;
            }
        }
        finally
        {
            ctx.Response.Close();
        }
    }
});

bool running=true;
Console.CancelKeyPress+=(_,e)=>
{
    e.Cancel=true;
    running=false;
};

try
{
    while(running)
    {
        int count=Math.Min(16,current.Length-pos);
        lock(packet)
        {
            Array.Fill(packet,(byte)0);
            Array.Copy(current,pos,packet,0,count);
        }

        pos+=count;

        Console.Write($"\rPage {path}: {pos}/{current.Length} bytes ({pos*100/current.Length}%)");

        if(pos>=current.Length)
        {
            Console.WriteLine();
        path++;
        while(!File.Exists("pages/"+path+".rtx"))
        {
            path++;
            if(path>255)
            {
                path=0;
            }
        }
        pos=0;
        current=File.ReadAllBytes("pages/"+path+".rtx");
        }

        Thread.Sleep(160);
    }
}
finally
{
    server.Stop();
}