
using System;
using System.Reflection;
namespace NestedClass;

public class AnotherClass
{
    public string Greet()
    {
        return "Hello from AnotherClass! 👋";
    }
}

public class OuterClass
{
    private string outerInstanceField = "Outer Class (Instance Field)";
    private static string outerStaticField = "Outer Class (Static Field)";
    public void AccessInnerMember()
    {
        Console.WriteLine("## 1. Outer Class accessing Inner Class ##");
        InnerClass inner = new InnerClass();
        string message = inner.DisplayInnerMessage();
        Console.WriteLine($"OuterClass received: '{message}'");
        Console.WriteLine(new string('-', 50));
    }

 
    public class InnerClass
    {
        public string DisplayInnerMessage()
        {
            return "Hello from InnerClass!";
        }
       
        public void AccessOuterMembers(OuterClass outerInstance)
        {
            Console.WriteLine("## 3. Inner Class accessing Outer Class ##");

            Console.WriteLine($"Accessed static member: '{OuterClass.outerStaticField}'");
            Console.WriteLine($"Accessed instance member: '{outerInstance.outerInstanceField}'");
            Console.WriteLine(new string('-', 50));
        }


        public void AccessAnotherClassMember()
        {
            Console.WriteLine("## 4. Inner Class accessing Another Class ##");
            AnotherClass other = new AnotherClass();
            string message = other.Greet();
            Console.WriteLine($"InnerClass received: '{message}'");
            Console.WriteLine(new string('-', 50));
        }
    }
}


public class ExternalClass
{

    public void AccessNestedClass()
    {
        Console.WriteLine("## 2. External Class accessing Inner Class ##");

        OuterClass.InnerClass inner = new OuterClass.InnerClass();

        string message = inner.DisplayInnerMessage();
        Console.WriteLine($"ExternalClass received: '{message}'");
        Console.WriteLine(new string('-', 50));
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        OuterClass myOuter = new OuterClass();
        ExternalClass myExternal = new ExternalClass();
        myOuter.AccessInnerMember();

        myExternal.AccessNestedClass();

    
        OuterClass.InnerClass myInner = new OuterClass.InnerClass();

      
        myInner.AccessOuterMembers(myOuter);

    
        myInner.AccessAnotherClassMember();

    }
}