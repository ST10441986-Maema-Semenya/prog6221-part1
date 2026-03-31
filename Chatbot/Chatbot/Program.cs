using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            await PlaySoundAsync();
            PlayBackgroundMusic();
            await DisplayAsciiArtAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
    //user11763240, 2019. how to play a.wav file using c#[online] Available at:< https://stackoverflow.com/questions/57124532/how-to-play-a-wav-file-using-c-sharp> [Accessed 26 May 2025].

    static async Task PlaySoundAsync()
    {
        // Use relative path from the executable's location
        string soundLocation = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recording", "Recording.wav");
        try
        {
            byte[] soundData = await Task.Run(() => File.ReadAllBytes(soundLocation));
            using (MemoryStream stream = new MemoryStream(soundData))
            {
                var player = new SoundPlayer(stream);
                player.PlaySync();
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Sound file not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while playing sound: {ex.Message}");
        }
    }

    static void PlayBackgroundMusic()
    {
        string soundLocation = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recording", "audio-club-amapiano-319840.wav");
        try
        {
            SoundPlayer player = new SoundPlayer(soundLocation);
            player.PlayLooping();
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Background music file not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while playing background music: {ex.Message}");
        }
    }

    static async Task DisplayAsciiArtAsync()
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(@"    
                                                                                                  
                                        ..::::------::::..                                         
                                 ..:-==++++++++++++++++++++==-:...                                 
                            ..:==++++++++++++++++++++++++++++++++==-..                             
                         .:=++++++++++++++++++++++++++++++++++++++++++=:.                          
                      .:=++++++++++++++++++++++++++++++++++++++++++++++++=:..                      
                    .=++++++++++++++++++++++++++++++++++++++++++++++++++++++=.                     
                 .:=++++++++++++++++++++++++++++++++++++++++++++++++++++++++++=:.                  
               .:=++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++=:.                
             .:=++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++=:.              
            .-++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++-.             
           .+++++++++++++++++++++++++++++++++==-:::==+++++++++++++++++++++++++++++++++:            
          -++++++++++++++++++++++++++++++-.......... ...-++++++++++++++++++++++++++++++-           
        .=++++++++++++++++++++++++++++=:..     .....   ....=++++++++++++++++++++++++++++=.         
       .=+++++++++++++++++++++++++++=:.  ...:+******+:..  ..:=+++++++++++++++++++++++++++=.        
      .=+++++++++++++++++++++++++++=.....:+************+:.....=+++++++++++++++++++++++++++=.       
     .-+++++++++++++++++++++++++++=.. ..=+***************=... .++++++++++++++++++++++++++++-.      
    .:++++++++++++++++++++++++++++-....=******************=.. .-+*++++++++++++++++++++++++++-.     
    :=++++++++++++++++++++++++++++.  .:+******************+:. ..+***++++++++++++++++++++++++=:     
   .-+++++++++++++++++++++++++++++.   -+******************+-    +*****+++++++++++++++++++++++-.    
   :=+++++++++++++++++++++++++++++.   -+******************+-    +******++++++++++++++++++++++=:.   
  .-++++++++++++++++++++++++++++++.   -+******************+-    +********+++++++++++++++++++++-.   
  .=++++++++++++++++++++++++++++++.   -+******************+-    +**********+++++++++++++++++++=.   
  :=++++++++++++++++++++++++++++++.   -+******************+-    +************++++++++++++++++++:   
 .:+++++++++++++++++++++++++-....      ......................     ...:+********++++++++++++++++:.  
 .:++++++++++++++++++++++++=:.                                       :=**********++++++++++++++-.  
 .:++++++++++++++++++++++++=:.                                       :=***********+++++++++++++-.  
 .:++++++++++++++++++++++++=:.                                       :=*************+++++++++++-.  
 .:++++++++++++++++++++++++=:.                                       :=***************+++++++++:.  
  :=+++++++++++++++++++++++=:.              ..=+**+=..               :=*****************+++++++:   
  .=+++++++++++++++++++++++=:.             ..+******+:.              :=*******************++++=.   
  .-+++++++++++++++++++++++=:.             .-********=.              :=*********************++-.   
   :=++++++++++++++++++++++=:.             ..+*******:.              :=**********************+:    
   .-++++++++++++++++++++++=:.              ..-****=..               :=**********************-.    
    :=+++++++++++++++++++++=:.               .:****:..               :=*********************+:     
    .:+++++++++++++++++++++=:.               .:****:..               :=********************+-.     
     .-++++++++++++++++++++=:.              ...::::...               :=*******************+=.      
      .=+++++++++++++++++++=:.                                       :=*******************+.       
       .=++++++++++++++++++=:.                                       :=******************+.        
        .=+++++++++++++++++=:.                                       :=*****************=.         
         .:++++++++++++++++=:.                                       .=****************-.          
           .+++++++++++++++++=--------------------------------------=+***************+:.           
            .-++++++++++++++++++****************************************************=.             
             .:=+++++++++++++++++*************************************************+:.              
               .:=+++++++++++++++++*********************************************+-.                
                  :=+++++++++++++++++*****************************************+:                   
                    .=+++++++++++++++++************************************+=.                     
                      .:=++++++++++++++++*******************************++:.                       
                         .:=+++++++++++++++*************************++=:.                          
                             .:==++++++++++++*******************++=-.                              
                                 ..:-==++++++++**********+++==-..                                  
                                         ..::::------::..                                          
                                                                                                  
    
        ");
        Console.ResetColor();

        Console.WriteLine("Please enter your name:");
        string name = Console.ReadLine();
        Console.WriteLine($"Hello, {name}! Welcome to the Cyber Security Chatbot.");

        string question;
        Random random = new Random();
        string currentTopic = string.Empty; // Track the current topic

        var responseDictionary = InitializeResponseDictionary();

        while (true)
        {
            Console.WriteLine("Ask questions: (type 'exit' to quit)");
            Console.ForegroundColor = ConsoleColor.Green;
            question = Console.ReadLine();
            Console.WriteLine();

            if (question.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                break; // Exit the loop
            }

            question = question.ToLowerInvariant().Trim();
            HandleSentiment(question, name, currentTopic);

            // Check for "tell me more" request based on current topic
            if (!string.IsNullOrEmpty(currentTopic) && question.Contains("tell me more"))
            {
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Thread.Sleep(1000);
                Console.WriteLine($"You asked about {currentTopic}. What specific information would you like to know?");
                Console.WriteLine("");
                continue; // Continue the loop to allow further input
            }

            // Handle keyword responses
            if (HandleKeywordResponses(question, responseDictionary, random, ref currentTopic))
            {
                continue; // If a response was handled, continue the loop
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Thread.Sleep(1000);
            Console.WriteLine("I didn't quite understand that. Could you please rephrase?");
            Console.WriteLine("=========================================================");
            Console.ResetColor();
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Thread.Sleep(1000);
        Console.WriteLine("Thank you for chatting with me. Goodbye!");
        Console.WriteLine(": )");
        Console.ForegroundColor = ConsoleColor.Blue;
    }

    static Dictionary<string, List<string>> InitializeResponseDictionary()
    {
        return new Dictionary<string, List<string>>
        {
            { "phishing", new List<string>
                {
                    "Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organizations.",
                    "Phishing uses disguised emails to trick you into providing sensitive information.",
                    "Always verify the sender's email address before clicking links.",
                    "Look for signs of phishing like poor grammar and urgent requests.",
                    "Never provide personal information through email links."
                }
            },
            { "safe browsing", new List<string>
                {
                    "Always keep your web browser and security software up to date.",
                    "Don’t enter sensitive information on public or shared computers.",
                    "Use a reputable ad blocker to reduce exposure to malicious ads.",
                    "Monitor your accounts regularly for any suspicious activity.",
                    "Use a VPN when browsing on public Wi-Fi networks for added privacy."
                }
            },
            { "malware", new List<string>
                {
                    "Always keep your operating system, antivirus, and software up to date.",
                    "Only download programs and apps from official or trusted sources.",
                    "Avoid clicking on email attachments or links from unknown senders.",
                    "Use real-time antivirus or anti-malware software and keep it active.",
                    "Regularly scan your device for malware, even if nothing seems wrong."
                }
            },
            { "ransomware", new List<string>
                {
                    "Train yourself and your team to recognize phishing and social engineering attacks.",
                    "Disconnect from the internet immediately if you suspect a ransomware infection.",
                    "Keep remote desktop services (RDP) disabled unless absolutely necessary and secured.",
                    "Segment your network to limit the spread of ransomware if it gets in.",
                    "Regularly test your backup and recovery process to ensure it works under pressure."
                }
            },
            { "scam", new List<string>
                {
                    "Be cautious of unsolicited messages asking for personal information.",
                    "Never send money or provide personal details to someone you don't know.",
                    "Scammers often create fake websites that look legitimate. Always verify the URL.",
                    "If an offer seems too good to be true, it probably is. Trust your instincts.",
                    "Enable spam filters and report phishing attempts to your email provider."
                }
            },
            { "privacy", new List<string>
                {
                    "Use two-factor authentication (2FA) for an extra layer of security.",
                    "Be cautious about the personal information you share on social media.",
                    "Regularly review and adjust your privacy settings on online accounts.",
                    "Use a VPN to protect your internet connection and hide your IP address.",
                    "Be aware of phishing attempts that try to steal your personal information."
                }
            },
            { "password", new List<string>
                {
                    "Use a mix of letters, numbers, and symbols in your passwords.",
                    "Avoid using the same password across multiple accounts.",
                    "Change your passwords regularly and immediately if you suspect a breach.",
                    "Consider using a password manager to generate and store complex passwords securely.",
                    "Enable two-factor authentication (2FA) wherever possible for added security."
                }
            }
        };
    }

    static void HandleSentiment(string question, string name, string currentTopic)
    {
        if (question.Contains("worried"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Thread.Sleep(1000);
            Console.WriteLine($"It's completely understandable to feel that way. Cybersecurity can be very daunting, {name}. How can I help you feel more secure?");
            Console.WriteLine("=========================================================");
        }
        else if (question.Contains("curious"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Thread.Sleep(1000);
            Console.WriteLine($"Curiosity is a great trait to have, {name}! What specific areas of cybersecurity are you interested in?");
            Console.WriteLine("=========================================================");
        }
        else if (question.Contains("frustrated"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Thread.Sleep(1000);
            Console.WriteLine("I understand that it can be frustrating. Let's work through your concerns together.");
            Console.WriteLine("=========================================================");
        }
        else if (question.Contains("interested"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Thread.Sleep(1000);
            Console.WriteLine($"Good to hear that you have an interest in  {currentTopic}. I will make a note of that.");
            Console.WriteLine("=========================================================");
        }
    }

    static bool HandleKeywordResponses(string question, Dictionary<string, List<string>> responseDictionary, Random random, ref string currentTopic)
    {
        // Handle conversational questions first
        if (question.Contains("how are you"))
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Thread.Sleep(1000);
            Console.WriteLine("I'm doing great, thanks for asking! I'm always ready to help you stay safe online. What cybersecurity topic can I assist you with today?");
            Console.WriteLine("=========================================================");
            Console.ResetColor();
            return true;
        }

        if (question.Contains("purpose") || question.Contains("what do you do") || question.Contains("what are you"))
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Thread.Sleep(1000);
            Console.WriteLine("My purpose is to help you stay safe in the digital world! I'm a Cyber Security Chatbot designed to educate and guide you on topics like phishing, malware, passwords, privacy, and more.");
            Console.WriteLine("=========================================================");
            Console.ResetColor();
            return true;
        }

        if (question.Contains("what can i ask") || question.Contains("what can you do") || question.Contains("help") || question.Contains("topics"))
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Thread.Sleep(1000);
            Console.WriteLine("You can ask me about the following cybersecurity topics:");
            Console.WriteLine("  - Phishing       : How to spot and avoid phishing attacks");
            Console.WriteLine("  - Safe Browsing  : Tips for browsing the internet safely");
            Console.WriteLine("  - Malware        : How to protect yourself from malicious software");
            Console.WriteLine("  - Ransomware     : What ransomware is and how to prevent it");
            Console.WriteLine("  - Scams          : How to identify and avoid online scams");
            Console.WriteLine("  - Privacy        : How to protect your personal information online");
            Console.WriteLine("  - Passwords      : How to create and manage strong passwords");
            Console.WriteLine("=========================================================");
            Console.ResetColor();
            return true;
        }

        // Existing foreach loop below stays unchanged
        foreach (var key in responseDictionary.Keys)
        {
            if (question.Contains(key))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Thread.Sleep(1000);
                Console.WriteLine(responseDictionary[key][random.Next(responseDictionary[key].Count)]);
                Console.WriteLine("=========================================================");
                currentTopic = key;
                return true;
            }
        }

        return false;
    }
}