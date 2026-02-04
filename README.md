# Overview

I developed a Simple File Encryption and Decryption Tool in C# to deepen my understanding of core programming concepts. My purpose for creating this software was to explore how basic programming constructs can be integrated to build practical applications. By implementing multiple encryption algorithms, I gained experience with different approaches to data transformation and protection.

The software provides basic file encryption capabilities with three different algorithms: XOR encryption, string reversal, and Caesar cipher. Users can encrypt files to protect their contents, decrypt previously encrypted files, calculate file checksums for integrity verification, and dynamically switch between encryption methods.

[Software Demo Video](https://youtu.be/vj7bbVnqlxk)

# Development Environment

I used Visual Studio Code 2022 for the creation of this program.

The application was built using C# and I utilized several .NET libraries:

- System: For core functionality and data types
- System.IO: For file input/output operations
- System.Text: For string manipulation and encoding

No external libraries or frameworks were required.

# Useful Websites

{Make a list of websites that you found helpful in this project}

- [Microsoft C# Documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Stack Overflow C# Questions](https://stackoverflow.com/questions/tagged/c%23)
- [TutorialsPoint C# Tutorial](https://www.tutorialspoint.com/csharp/index.htm)

# Future Work

While the current version is functional, several improvements could enhance its usability and capabilities:

- Add file size handling - Implement streaming for large files instead of reading entire files into memory
- Improve encryption strength - At first I wanted to implement more sophisticated algorithms like AES or implement key-based encryption since they are more secure.
- Create a graphical user interface
- Add batch processing
- Include file metadata preservation - Maintain original file timestamps and attributes after encryption
- And many others...
