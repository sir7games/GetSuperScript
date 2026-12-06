using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Convert to Superscript[Alphanumeric Only]:");
string input = Console.ReadLine();

String ConvertToSuperscript(string text)
{
    string superscript = "";
    foreach (char c in text)
    {
        switch (c)
        {
            case '0': superscript += '⁰'; break;
            case '1': superscript += '¹'; break;
            case '2': superscript += '²'; break;
            case '3': superscript += '³'; break;
            case '4': superscript += '⁴'; break;
            case '5': superscript += '⁵'; break;
            case '6': superscript += '⁶'; break;
            case '7': superscript += '⁷'; break;
            case '8': superscript += '⁸'; break;
            case '9': superscript += '⁹'; break;
            case 'a': superscript += 'ᵃ'; break;
            case 'b': superscript += 'ᵇ'; break;
            case 'c': superscript += 'ᶜ'; break;
            case 'd': superscript += 'ᵈ'; break;
            case 'e': superscript += 'ᵉ'; break;
            case 'f': superscript += 'ᶠ'; break;
            case 'g': superscript += 'ᵍ'; break;
            case 'h': superscript += 'ʰ'; break;
            case 'i': superscript += 'ⁱ'; break;
            case 'j': superscript += 'ʲ'; break;
            case 'k': superscript += 'ᵏ'; break;
            case 'l': superscript += 'ˡ'; break;
            case 'm': superscript += 'ᵐ'; break;
            case 'n': superscript += 'ⁿ'; break;
            case 'o': superscript += 'ᵒ'; break;
            case 'p': superscript += 'ᵖ'; break;
            case 'r': superscript += 'ʳ'; break;
            case 's': superscript += 'ˢ'; break;
            case 't': superscript += 'ᵗ'; break;
            case 'u': superscript += 'ᵘ'; break;
            case 'v': superscript += 'ᵛ'; break;
            case 'w': superscript += 'ʷ'; break;
            case 'x': superscript += 'ˣ'; break;
            case 'y': superscript += 'ʸ'; break;
            case 'z': superscript += 'ᶻ'; break;
            case 'A': superscript += 'ᴬ'; break;
            case 'B': superscript += 'ᴮ'; break;
            case 'C': superscript += 'ᶜ'; break; 
            case 'D': superscript += 'ᴰ'; break;
            case 'E': superscript += 'ᴱ'; break;
            case 'F': superscript += 'ᶠ'; break;    
            case 'G': superscript += 'ᴳ'; break;
            case 'H': superscript += 'ᴴ'; break;
            case 'I': superscript += 'ᴵ'; break;
            case 'J': superscript += 'ᴶ'; break;
            case 'K': superscript += 'ᴷ'; break;
            case 'L': superscript += 'ᴸ'; break;
            case 'M': superscript += 'ᴹ'; break;
            case 'N': superscript += 'ᴺ'; break;
            case 'O': superscript += 'ᴼ'; break;
            case 'P': superscript += 'ᴾ'; break;
            case 'Q': superscript += 'ꟴ'; break;
            case 'R': superscript += 'ᴿ'; break;
            case 'S': superscript += 'ˢ'; break;
            case 'T': superscript += 'ᵀ'; break;
            case 'U': superscript += 'ᵁ'; break;
            case 'V': superscript += 'ⱽ'; break;
            case 'W': superscript += 'ᵂ'; break;
            case 'X': superscript += 'ˣ'; break;
            case 'Y': superscript += 'ʸ'; break;
            case 'Z': superscript += 'ᶻ'; break;

            default: superscript += c; break; // Keep other characters unchanged
        }
    }
    return superscript;
}

Console.WriteLine(ConvertToSuperscript(input));
Console.WriteLine("Press [ENTER] to Exit...");
Console.ReadLine();
