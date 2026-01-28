using System.Security.Cryptography;
using System.Text;

namespace Lab5Lib
{
    public interface IWriter
    {
        string? Save(string? message);
    }

    public class FileWriter : IWriter
    {
        string filename = Constant.FileName;
        public string FileName { get { return this.filename; } }
        public FileWriter(
            string ? filename = null
            )
        {
            this.filename = filename ?? Constant.FileName;
        }
        public string? Save(string? message)
        {
            File.WriteAllText(filename, message ?? string.Empty);
            return filename;
        }
    }

    public class StrWriter : IWriter
    {
        public string? Save(string ? message)
        {
            return message;
        }
    }

    public abstract class Decorator : IWriter
    {
        protected IWriter? _writer;
        public Decorator (IWriter writer)
        {
            this._writer = writer;
        }

        public virtual string ? Save(string ? message)
        {
            return _writer?.Save(message);
        }
    }

    public class DecSHA512 : Decorator
    {
        public DecSHA512(IWriter writer) : base(writer) { }
        public override string? Save(string? message)
        {
            message ??= string.Empty;

            if (message.Contains(Constant.Delimiter))
                return _writer?.Save(message); 

            using var sha512 = SHA512.Create();
            var dataBytes = Encoding.UTF8.GetBytes(message);
            var hashedData = sha512.ComputeHash(dataBytes);
            var hashedMessage = Convert.ToBase64String(hashedData);

            var decoratedMessage = $"{message}{Constant.Delimiter}{hashedMessage}";
            return _writer?.Save(decoratedMessage);
        }

    }

    public class DecMD5 : Decorator
    {
        public DecMD5(IWriter writer) : base(writer) { }
        public override string? Save(string? message)
        {
            var md5 = MD5.Create();
            var dataBytes = Encoding.UTF8.GetBytes(message ?? string.Empty);
            var encryptedData = md5.ComputeHash(dataBytes);
            var hashedMessage = Convert.ToBase64String(encryptedData);
            var decoratedMessage = $"{message}{Constant.Delimiter}{hashedMessage}";
            return _writer?.Save(decoratedMessage);
        }
    }

    public class DecRSA : Decorator
    {
        public DecRSA(IWriter writer) : base(writer) { }

        public override string? Save(string? message)
        {
            message ??= string.Empty;

            int k1 = message.IndexOf(Constant.Delimiter);
            if (k1 == -1) throw new Exception("delimiter not found");

            string text = message.Substring(0, k1);
            string hash = message.Substring(k1 + 1); 

            string publicKeyXml;
            using (var rsa = new RSACryptoServiceProvider())
            {
                publicKeyXml = rsa.ToXmlString(false); 
            }

            string result = $"{text}{Constant.Delimiter}{hash}{Constant.Delimiter}{publicKeyXml}";
            return _writer?.Save(result);
        }
    }


    public static class Constant
    {
        public const char Delimiter = '\uffff';
        public const string FileName = "DP.txt";
    }
}
