using System;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using AnimalLibrary; 

namespace ReflectionXmlGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            Assembly assembly = typeof(Animal).Assembly;

            XElement root = new XElement("ClassDiagram");

            Type[] types = assembly.GetTypes();

            foreach (Type type in types)
            {
                if (type.Namespace != "AnimalLibrary" || type.IsEnum)
                    continue;

                XElement classElement = new XElement("Class",
                    new XAttribute("Name", type.Name));

                var commentAttr = type.GetCustomAttribute<CustomCommentAttribute>();
                if (commentAttr != null)
                {
                    classElement.Add(new XElement("Comment", commentAttr.Comment));
                }

                XElement propsElement = new XElement("Properties");
                foreach (var prop in type.GetProperties())
                {
                    propsElement.Add(new XElement("Property",
                        new XAttribute("Name", prop.Name),
                        new XAttribute("Type", prop.PropertyType.Name)));
                }
                classElement.Add(propsElement);

                XElement methodsElement = new XElement("Methods");
                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (!method.IsSpecialName)
                    {
                        methodsElement.Add(new XElement("Method",
                            new XAttribute("Name", method.Name),
                            new XAttribute("ReturnType", method.ReturnType.Name)));
                    }
                }
                classElement.Add(methodsElement);

                root.Add(classElement);
            }

            XDocument doc = new XDocument(root);
            string fileName = "AnimalDiagram.xml";
            doc.Save(fileName);

            Console.WriteLine($"Файл {fileName} успешно создан!");
            Console.WriteLine("\nСодержимое XML\n");
            Console.WriteLine(doc.ToString());
            Console.ReadKey();
        }
    }
}