namespace ConsoleApp14.Tasks;


public class FileOrganizer
{
    public static void Organize(string sourceFolder)
    {
       
        string docsFolder = Path.Combine(sourceFolder, "Docs");
        string imagesFolder = Path.Combine(sourceFolder, "Images");
        string miscFolder = Path.Combine(sourceFolder, "Misc");

       
        Directory.CreateDirectory(docsFolder);
        Directory.CreateDirectory(imagesFolder);
        Directory.CreateDirectory(miscFolder);

     
        string[] files = Directory.GetFiles(sourceFolder);

        foreach (var file in files)
        {
           
            if (Directory.Exists(file)) continue;

            string extension = Path.GetExtension(file).ToLower();
            string fileName = Path.GetFileName(file);
            string destination = miscFolder; 

            
            if (extension == ".txt")
                destination = docsFolder;
            else if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                destination = imagesFolder;

            
            string destPath = Path.Combine(destination, fileName);

            
            File.Move(file, destPath, true);
        }

        Console.WriteLine("Files organized successfully!");
    }
}