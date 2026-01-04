using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;

namespace EmptyApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //instance of webapp builder class
            var builder = WebApplication.CreateBuilder(args);
            //instance of webapp
            var app = builder.Build();

            //route => http methods + url + content
            //app.MapGet("/", async (HttpContext context) => {
            //    string path = context.Request.Path;
            //    string method = context.Request.Method;

            //    string id = "";
            //    string name = "";

            //    if (context.Request.Query.ContainsKey("id") &&
            //    context.Request.Query.ContainsKey("name"))
            //    {
            //        id = context.Request.Query["id"];
            //        name = context.Request.Query["name"];


            //    }

            //    ////https://localhost:port/?id=1&name="suresh"



            //    ////StreamReader reader = new StreamReader(context.Response.Body);
            //    ////string data = await reader.ReadToEndAsync();
            //    ////Dictionary<string, StringValues> dict = QueryHelpers.ParseQuery(data);

            //    return "Id : "+ id + "\n Name : "+ name;

            //    //return "Hiiiiiiiiiiii";

            //});



            //run 
            app.Run(async (HttpContext context) =>
                {
                string method = context.Request.Method;

                if (context.Request.Path == "/" || context.Request.Path == "/Home")
                {
                    context.Response.StatusCode = 200;
                    var str1 = "Madam";

                    int Factorial(int a)
                    {
                        if (a == 0) return 1;
                        return a * Factorial(a - 1);
                    }

                    await context.Response.WriteAsync("Home Path" + context.Request.Headers["User-Agent"] + "\n\n" + new String(str1.Reverse().ToArray()) +"\n\n"+ Factorial(5));

                }
                else if (context.Request.Path == "/Category")
                {
                    StreamReader reader= new StreamReader(context.Request.Body);
                    string data=await reader.ReadToEndAsync();
                    Dictionary<string, StringValues> dict = QueryHelpers.ParseQuery(data);

                    string id = "";
                    string name = "";

                    if (dict.ContainsKey("id"))
                    {
                        id = dict["id"];
                    }

                    if (dict.ContainsKey("name"))
                    {
                        name = dict["name"][0];
                    }

                    context.Response.StatusCode = 300;
                    await context.Response.WriteAsync("Category Path\n "+ "Id: "+id+"\nName: "+name);

                }
                else if (context.Request.Path == "/Product")
                {
                    //string id = "";
                    //string name = "";
                    context.Response.StatusCode = 200;

                    if (context.Request.Query.ContainsKey("id") &&
                    context.Request.Query.ContainsKey("name"))
                    {
                        string id = context.Request.Query["id"];
                        string name = context.Request.Query["name"];

                        await context.Response.WriteAsync("Id: " + id + "\nName: " + name);
                        return;
                    }

                    await context.Response.WriteAsync("Product Path");
                }
                else
                {
                    context.Response.StatusCode = 404;
                    await context.Response.WriteAsync("No Path to redirect");
                }

                await context.Response.WriteAsync("\nHello");
            });

          app.Run();
        }
    }
}
