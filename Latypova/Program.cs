using Picturespace;

class Program
{
    static List<ImageItem> CreateImage()
    {
        List<ImageItem> images = new List<ImageItem>();
        for (int i = 0; i < 32; i++)
        {
            images.Add(new ImageItem
            {
                Id = i+1,
                Name = $"{i + 1}.jpg",
                Way = $"@\"C:\\Users\\lilti\\source\\DZ5\\Latypova\\pictures\\{i + 1}.jpg"
            });
            images.Add(new ImageItem
            {
                Id = i+1,
                Name = $"{i + 1}.jpg",
                Way = $"@\"C:\\Users\\lilti\\source\\DZ5\\Latypova\\pictures\\{i + 1}.jpg"
            });
        }

        return images;
    }
    static List<ImageItem> ShufflePictures(List<ImageItem> list)
    {
        Random random = new Random();
        List<ImageItem> shuffled = new List<ImageItem>(list);
        int n = shuffled.Count();
        for (int i = n - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            ImageItem temp = shuffled[i];
            shuffled[i] = shuffled[j];
            shuffled[j] = temp;
        }
        return shuffled;
    }
    static void PrintImages(List<ImageItem> images)
    {
        for (int i = 0; i < images.Count(); i++)
        {
            Console.WriteLine($"{i+1}:{images[i].Name}");
        }
    }
    static void Main(string[] args)
    {
        //Упражнение 1
        Console.WriteLine("\tУпражнение 1");
        List<ImageItem> images = CreateImage();
        Console.WriteLine("Исходный список картинок:");
        PrintImages(images);
        List<ImageItem> shuffledImages = ShufflePictures(images);
        Console.WriteLine("\nПеремешанный список картинок:");
        PrintImages(shuffledImages);
    }
}