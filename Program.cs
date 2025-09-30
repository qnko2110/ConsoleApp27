using System;

namespace ConsoleApp27
{
    class Program
    {
        static void Main(string[] args)
        { 
            Tree tr = new Tree();
            AppleTree apple = new AppleTree();
            CherryTree cherry = new CherryTree();
            Console.WriteLine("For apple-tree press 1, for cherry-tree press 2");
            short n = Int16.Parse(Console.ReadLine());
            switch (n)
            {
                case 1: tr = apple;
                    break;
                case 2: tr = cherry;
                    break;
            }
            tr.Info();
        }
    }
    class Tree
    {
        public virtual void Info()
        {
            Console.WriteLine("It is just a tree");
        }
    }
        class AppleTree: Tree
        {
            public override void Info()
            {
                Console.WriteLine("This is an apple-tree");
            }
        }
    
    class CherryTree: Tree
    {
        public override void Info()
        {
            Console.WriteLine("This is a cherry-tree");
        }
    }
}
