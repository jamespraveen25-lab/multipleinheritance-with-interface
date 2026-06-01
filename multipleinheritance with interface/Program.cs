
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace multipleinheritance_with_interface
{
    interface iphonebasic
    {
        void calling();
        void receving();
        void sendmessage();
        void endcall();
    }
    class iphonese:iphonebasic
    {
        public void calling()
        {
            Console.WriteLine("iphonese is calling");
        }
        public void receving()
        {
            Console.WriteLine("iphonese is receving the calls");
        }
        public void sendmessage()
        {
            Console.WriteLine("iphonese is sending message calls");
        }
        public void endcall()
        {
            Console.WriteLine("iphone is end call");
        }
    }
    interface iphoneadvance
    {

        void faceid();
        void videocalling();
        void airdrop();
    }
    class iphone16 : iphonebasic, iphoneadvance
    {
        public void calling()
        {
            Console.WriteLine("iphone16 is calling");
        }
        public void receving()
        {
            Console.WriteLine("iphone16 is reciving calls");
        }
        public void sendmessage()
        {
            Console.WriteLine("iphone16 is sending messages");
        }
        public void endcall()
        {
            Console.WriteLine("iphone16 is endcall");
        }
        public void faceid()
        {
            Console.WriteLine("iphone16 face id authentication");
        }
        public void videocalling()
        {
            Console.WriteLine("iphone16 support videocalling");
        }
        public void airdrop()
        {
            Console.WriteLine("iphone16 is sharing files");
        }
    }
     
    
        
    internal class Program
    {
        static void Main(string[] args)
        {
            iphonebasic obj = new iphonese();
            obj.calling();
            obj.receving();
            obj.sendmessage();
            obj.endcall();
            obj = new iphone16();
            obj.calling();
            obj.receving();
            obj.sendmessage();
            obj.endcall();
            iphoneadvance obj2 = new iphone16();
            obj2.faceid();
            obj2.videocalling();
            obj2.airdrop();

        }
    }
}
