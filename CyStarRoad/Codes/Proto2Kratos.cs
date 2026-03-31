using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;
using System.Text.RegularExpressions;
using Aurora.Framework;

//using System.Diagnostics;
namespace EdtUtil
{
    public enum EFileNameConvertType
    {
        EFileNameConvertType_None = 0,      // 不做转换
        EFileNameConvertType_Upper = 1,     // 转换成大写
        EFileNameConvertType_Lower = 2,     // 转换成小写
    }
    public static class EdtUtil
    {
        public static Process CreateShellExProcess(string cmd, string args, string workingDir = "")
        {
            var pStartInfo = new ProcessStartInfo(cmd);
            pStartInfo.Arguments = args;
            pStartInfo.CreateNoWindow = false;
            pStartInfo.UseShellExecute = true;
            pStartInfo.RedirectStandardError = false;
            pStartInfo.RedirectStandardInput = false;
            pStartInfo.RedirectStandardOutput = false;
            if (!string.IsNullOrEmpty(workingDir))
            {
                pStartInfo.WorkingDirectory = workingDir;
            }

            return Process.Start(pStartInfo);
        }

        public static void RunBat(string batfile, string args, string workingDir = "")
        {
            var p = CreateShellExProcess(batfile, args, workingDir);
            p.WaitForExit();
            p.Close();
        }

        public static string FormatPath(string path)
        {
            path = path.Replace("/", "\\");
            if (Application.platform == RuntimePlatform.OSXEditor)
            {
                path = path.Replace("\\", "/");
            }

            return path;
        }

        public static bool CheckHasOneTypeFile(string path, string inExtension) 
        {
            if(!Directory.Exists(path))
                return false;

            // 获取文件夹下所有文件
            string[] files = Directory.GetFiles(path);

            foreach (string file in files)
            {
                // 获取文件扩展名
                string extension = Path.GetExtension(file);

                // 检查文件类型
                if (extension == inExtension)
                {
                    return true;
                }
            }

            return false;
        }

        public static void DelOneTypeFile(string path, string inExtension)
        {
            if (!Directory.Exists(path))
                return;

            // 获取文件夹下所有文件
            string[] files = Directory.GetFiles(path, inExtension);
            foreach (string file in files)
            {
                File.Delete(file);
            }
        }

        //!拷贝某一类型文件到另一个文件夹下
        public static void MoveOneTypeFileToDic(string dstPath, string srcPath, string inExtension,
            EFileNameConvertType convertType = EFileNameConvertType.EFileNameConvertType_None)
        {
            if (!Directory.Exists(srcPath))
                return;

            if (!Directory.Exists(dstPath))
                Directory.CreateDirectory(dstPath);

            // 获取文件夹下所有文件
            string[] files = Directory.GetFiles(srcPath, inExtension);
            foreach (string file in files)
            {
                // 获取文件名
                string fileName = Path.GetFileName(file);
                switch(convertType)
                {
                    case EFileNameConvertType.EFileNameConvertType_Upper:
                        fileName = fileName.ToUpper();
                        break;
                    case EFileNameConvertType.EFileNameConvertType_Lower:
                        fileName = fileName.ToLower();
                        break;
                }
                // 创建目标路径
                string destFile = Path.Combine(dstPath, fileName);
                // 复制文件
                if (File.Exists(destFile))
                {
                    File.Delete(destFile);
                }
                File.Move(file, destFile);
            }
        }

        public static void CopyOneFileToDic(string dstPath, string srcPath, string fileName,
            EFileNameConvertType convertType = EFileNameConvertType.EFileNameConvertType_None)
        {
            if (!Directory.Exists(srcPath))
                return;

            string srcFile = Path.Combine(srcPath, fileName);
            if (!File.Exists(srcFile))
                return;

            if (!Directory.Exists(dstPath))
                Directory.CreateDirectory(dstPath);

            switch (convertType)
            {
                case EFileNameConvertType.EFileNameConvertType_Upper:
                    fileName = fileName.ToUpper();
                    break;
                case EFileNameConvertType.EFileNameConvertType_Lower:
                    fileName = fileName.ToLower();
                    break;
            }
            // 创建目标路径
            string destFile = Path.Combine(dstPath, fileName);
            // 复制文件
            File.Copy(srcFile, destFile, true);
        }
    }
}

namespace Proto2Kratos
{
    public static class Proto2Kratos
    {
        public static readonly char[] splitChars = { ' ', '\t' };
        public static readonly string SrcKratosPath = $"{Application.dataPath}/../../../Server/liteframe/api/microservices/";
        public static readonly string DstKratosPath = $"{Application.dataPath}/../Tools/KratosProto/";
        
#if UNITY_EDITOR
        [MenuItem("Tools/微服务协议/Proto2Kratos")]
        public static void Export()
        {
            // 拷贝所有微服务proto文件
            CopyAllKratosProto();
            
            //! 生成Grpc的dotnet的消息文件
            GenDotNetCS.Proto2GrpcMessage();

            //! 生成GrpcService相关文件
            GenDotNetCS.Proto2GrpcService();

            //! 拷贝proto文件
            GenGolang.GenAllGolangGrpc();

            //! 根据http.proto生成dotnet的消息文件
            GenHttpProto.Proto2CS();
            
            //! 生成客户端websocket相关
            GenWebsocketProto.Proto2ClientWebSc();

            //! 生成服务器端websocket相关
            GenWebsocketProto.Proto2ServerWebSc();
            
            //! 生成inner outer 相关消息
            GenInnerProto2CS.Proto2CS();
        }

        /// <summary>
        /// 拷贝所有微服务消息协议。
        /// </summary>
        private static void CopyAllKratosProto()
        {
            string[] files = Directory.GetFiles(SrcKratosPath, "*.proto", SearchOption.AllDirectories);
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string dstFilePath = $"{DstKratosPath}{fileName}";
                if (File.Exists(dstFilePath))
                {
                    File.Delete(dstFilePath);
                }
                File.Copy(file, dstFilePath, true);
            }
        }
#endif
        public static void Map(StringBuilder sb, string ns, string newline, bool bProtoMember = false)
        {
            int start = newline.IndexOf("<") + 1;
            int end = newline.IndexOf(">");
            string types = newline.Substring(start, end - start);
            string[] ss = types.Split(",");
            string keyType = ConvertType(ss[0].Trim());
            string valueType = ConvertType(ss[1].Trim());
            string tail = newline.Substring(end + 1);
            ss = tail.Trim().Replace(";", "").Split(" ");
            string v = ss[0];
            string n = ss[2];

            //sb.Append("\t\t[MongoDB.Bson.Serialization.Attributes.BsonDictionaryOptions(MongoDB.Bson.Serialization.Options.DictionaryRepresentation.ArrayOfArrays)]\n");

            if (bProtoMember)
            {
                sb.Append($"\t\t[ProtoMember({n})]\n");
            }
            sb.Append($"\t\tpublic Dictionary<{keyType}, {valueType}> {v} {{ get; set; }}\n");
        }

        public static void Repeated(StringBuilder sb, string ns, string newline, bool bProtoMember = false)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);
                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string type = ss[1];
                type = ConvertType(type);
                string name = ss[2];
                int n = int.Parse(ss[4]);
                if (bProtoMember)
                {
                    sb.Append($"\t\t[ProtoMember({n})]\n");
                }
                sb.Append($"\t\tpublic List<{type}> {name} {{ get; set; }}\n\n");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }

        public static void EnumValue(StringBuilder sb, string ns, string newline)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);

                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string valueType = ss[0];

                valueType = ConvertType(valueType);
                string value = null;

                if (ss.Length > 1)
                {
                    value = ss[2];
                    int n = int.Parse(value);

                    sb.Append($"\t\t{valueType} = {value},\n\n");
                }
                else
                {
                    sb.Append($"\t\t{valueType},\n\n");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }

        public static string ConvertType(string type)
        {
            string typeCs = "";
            switch (type)
            {
                case "int16":
                    typeCs = "short";
                    break;
                case "int32":
                    typeCs = "int";
                    break;
                case "bytes":
                    typeCs = "byte[]";
                    break;
                case "uint32":
                    typeCs = "uint";
                    break;
                case "long":
                    typeCs = "long";
                    break;
                case "int64":
                    typeCs = "long";
                    break;
                case "uint64":
                    typeCs = "ulong";
                    break;
                case "uint16":
                    typeCs = "ushort";
                    break;
                default:
                    typeCs = type;
                    break;
            }

            return typeCs;
        }

        public static void Members(StringBuilder sb, string newline, bool isRequired, bool bProtoMember = false)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);
                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string type = ss[0];
                string name = ss[1];
                int n = int.Parse(ss[3]);
                string typeCs = ConvertType(type);

                if (bProtoMember)
                {
                    sb.Append($"\t\t[ProtoMember({n})]\n");
                }
                sb.Append($"\t\tpublic {typeCs} {name} {{ get; set; }}\n\n");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }
    }

#region 生成Grpc相关

    public static class GenDotNetCS
    {
        public static string protoDir = Application.dataPath + "/../Tools/KratosProto/";

        public static string serverGrpcMessagePath =
            Application.dataPath + "/../../../Server/Code/Src/Common/Generate/Grpc/Message/";

        public static string worldGrpcServicePath =
            Application.dataPath + "/../../../Server/Code/Src/World/GrpcService/";

        public static string serverGrpcServicePath =
            Application.dataPath + "/../../../Server/Code/Src/Server/GrpcService/";
        
        public static string loginGrpcServicePath =
            Application.dataPath + "/../../../Server/Code/Src/Login/GrpcService/";

        public static string GMTGrpcServicePath =
            Application.dataPath + "/../../../Server/Code/Src/GMT/GrpcService/";

        private static readonly char[] splitChars = { ' ', '\t' };
        private static string lastAttributeStr;

        public static void Proto2GrpcMessage()
        {
            if (!Directory.Exists(serverGrpcMessagePath))
            {
                Directory.CreateDirectory(serverGrpcMessagePath);
            }

            var path = EdtUtil.EdtUtil.FormatPath(protoDir);
            if (!File.Exists(path + "GenDotNetGrpc.bat"))
            {
                Debug.Log("GenDotNetGrpc.bat does not exist in " + protoDir + " !");
                return;
            }

            EdtUtil.EdtUtil.DelOneTypeFile(protoDir, "*.cs");
            EdtUtil.EdtUtil.RunBat("GenDotNetGrpc.bat", "", path);

            if (EdtUtil.EdtUtil.CheckHasOneTypeFile(protoDir, ".cs"))
            {
                Debug.Log("Proto2GrpcMessage Success, .Net CS Message!!!");
            }
            else
            {
                Debug.LogWarning("Proto2GrpcMessage Fail!!!");
                return;
            }

            EdtUtil.EdtUtil.MoveOneTypeFileToDic(serverGrpcMessagePath, protoDir, "*.cs");
        }

        public static void Proto2GrpcService()
        {
            /*
            if (Directory.Exists(worldGrpcServicePath))
            {
                Directory.Delete(worldGrpcServicePath, true);
            }

            if (Directory.Exists(serverGrpcServicePath))
            {
                Directory.Delete(serverGrpcServicePath, true);
            }
            */

            string[] fls = Directory.GetFiles(protoDir, "*.proto");
            foreach (string s in fls)
            {
                string fileName = Path.GetFileNameWithoutExtension(s);
                ProtoFile2Services(fileName);
            }
        }

        public static void ProtoFile2Services(string fileName)
        {
            string packageName = "";
            string serviceName = "";
            List<string> listAddressType = new List<string>();
            System.Collections.Generic.List<string> serverType = new List<string>();

            bool isServiceStart = false;
            List<string> serviceContent = new();
            string proto = Path.Combine(protoDir, $"{fileName}.proto");
            string fileContent = File.ReadAllText(proto);
            foreach (string line in fileContent.Split('\n'))
            {
                string newline = line.Trim();

                if (newline == "")
                {
                    continue;
                }

                if (newline.StartsWith("package"))
                {
                    packageName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    packageName = packageName.Remove(packageName.Length - 1);
                    continue;
                }

                if (newline.StartsWith("//ServiceStart"))
                {
                    serviceContent.Clear();
                    isServiceStart = true;
                    continue;
                }

                if (newline.StartsWith("//GrpcAddressType"))
                {
                    listAddressType.Add(newline.Split(":", StringSplitOptions.RemoveEmptyEntries)[1]);
                    continue;
                }

                if (newline.StartsWith("//GrpcServerType"))
                {
                    var typyStr = newline.Split(":", StringSplitOptions.RemoveEmptyEntries)[1];
                    serverType = new System.Collections.Generic.List<string>(typyStr.Split(",", StringSplitOptions.RemoveEmptyEntries));
                    continue;
                }

                if (isServiceStart) //一个
                {
                    if (line.StartsWith("service"))
                    {
                        serviceName = line.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    }

                    if (newline.StartsWith("//ServiceEnd"))
                    {
                        isServiceStart = false;
                        if (serverType.Contains("all"))
                        {
                            ProtoService2GrpcServiceCSFile(packageName, listAddressType, false, serviceName, worldGrpcServicePath,
                                serviceContent);  
                            ProtoService2GrpcServiceCSFile(packageName, listAddressType, false, serviceName, GMTGrpcServicePath,
                                serviceContent);
                            ProtoService2GrpcServiceCSFile(packageName, listAddressType, true, serviceName, serverGrpcServicePath,
                                serviceContent);
                            ProtoService2GrpcServiceCSFile(packageName, listAddressType, true, serviceName, loginGrpcServicePath,
                                serviceContent);
                        }
                        else
                        {
                            bool defaultSrv = true;
                            if (serverType.Contains("server"))
                            {
                                ProtoService2GrpcServiceCSFile(packageName, listAddressType, true, serviceName, serverGrpcServicePath,
                                    serviceContent);

                                defaultSrv = false;
                            }

                            if (serverType.Contains("login"))
                            {
                                ProtoService2GrpcServiceCSFile(packageName, listAddressType, true, serviceName, loginGrpcServicePath,
                                    serviceContent);
                                
                                defaultSrv = false;
                            }
                            
                            if (serverType.Contains("world") ||  defaultSrv)
                            {
                                ProtoService2GrpcServiceCSFile(packageName, listAddressType, false, serviceName, worldGrpcServicePath,
                                    serviceContent);
                                
                            }
                            if (serverType.Contains("GMT"))
                            {
                                ProtoService2GrpcServiceCSFile(packageName, listAddressType, false, serviceName, GMTGrpcServicePath,
                                    serviceContent);
                                
                            }
                        }
                        continue;
                    }

                    serviceContent.Add(newline);
                }
            }
        }

        public static void ProtoService2GrpcServiceCSFile(string packetName, List<string> listAddressType,
            bool isServer, string serviceName,string path,
            List<string> serviceContent)
        {
            string[] words = packetName.Split('.');
            for (int i = 0; i < words.Length; i++)
            {
                words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
            }

            packetName = string.Join(".", words);

            string ns = "Aurora.Game";

            string serviceClassName = serviceName + "Service";
            string serviceClientName = serviceName + "Client";

            StringBuilder sb = new StringBuilder();
            sb.Append("//*********************************************************\n");
            sb.Append("// Author: This doc is generated by GRPC-Editor.\n");
            sb.Append("//         Do not modify!!!!\n");
            sb.Append("//*********************************************************\n\n");

            sb.Append("using Aurora.Framework;\n");
            sb.Append("using Aurora.Server;\n");
            sb.Append($"using {packetName};\n");
            sb.Append($"using static {packetName}.{serviceName};\n\n");
            sb.Append($"namespace {ns}\n"); //using static Dotnetgrpc.ServerState;
            sb.Append("{\n");
            for (int iIndex = 0; iIndex < listAddressType.Count; ++iIndex)
            {
                sb.Append(
                    $"\t[GrpcAttribute(GrpcAddressType.{listAddressType[iIndex]}, typeof({serviceClassName}), typeof({serviceClientName}))]\n");
            }

            sb.Append(
                $"\tpublic class {serviceClassName} : GrpcBaseService<{serviceClientName}, {serviceClassName}>\n");
            sb.Append("\t{\n");

            sb.Append($"\t\tpublic {serviceClassName}()\n");
            sb.Append("\t\t{\n\n");
            sb.Append("\t\t}\n");

            sb.Append($"\t\tpublic {serviceClassName}({serviceClientName} inClient) : base(inClient)\n");
            sb.Append("\t\t{\n\n");
            sb.Append("\t\t}\n");
            
            var funcNameList = new List<string>();
            var requestMsgNameList = new List<string>();
            foreach (string line in serviceContent)
            {
                if (line.StartsWith("rpc"))
                {
                    string pattern = @"rpc (\w+)\((\w+)\) returns \((\w+)\)";
                    Match match = Regex.Match(line, pattern);
                    if (match.Success)
                    {
                        string funcName = match.Groups[1].Value;
                        string requestMsgName = match.Groups[2].Value;
                        string replyName = match.Groups[3].Value;
                        GenGrpcFunc(sb, funcName, requestMsgName, replyName, isServer);
                        funcNameList.Add(funcName);
                        requestMsgNameList.Add(requestMsgName);
                    }
                }
            }

            GenServiceRequestAsyncFunc(sb, funcNameList, requestMsgNameList, isServer);
            sb.Append("\t}\n");
            sb.Append("}\n");
            
            GenerateCS(sb, path, serviceName + "Service");
        }

        private static void GenGrpcFunc(StringBuilder sb, string funcName, string requestMsgName, string replyName)
        {
            string asyncFuncName = funcName + "Async";

            //先写外部调用
            sb.Append($"\t\tpublic async ATask<{replyName}> {asyncFuncName}({requestMsgName} req)\n");
            sb.Append("\t\t{\n");
            sb.Append(
                "\t\t\tGrpcServiceMgrComponent grpcMgr = Stage.Instance.GetComponent<GrpcServiceMgrComponent>();\n");
            sb.Append("\t\t\tif (grpcMgr == null) \n");
            sb.Append("\t\t\t{\n");
            sb.Append("\t\t\t\treturn null;\n");
            sb.Append("\t\t\t}\n");
            sb.Append("\n");
            sb.Append("\t\t\tvar grpcInfo = grpcMgr.AddGrpcInfo(req);\n");

            sb.Append("\n");

            sb.Append($"\t\t\t{funcName}_Continue(req, grpcInfo.CurRpcID).Coroutine();\n");

            sb.Append($"\t\t\treturn await grpcInfo.Tcs as {replyName};\n");
            sb.Append("\t\t}\n");
            sb.Append("\n");

            //再写Continue
            sb.Append($"\t\tprivate async ATask {funcName}_Continue({requestMsgName} req, int nGrpcID)\n");
            sb.Append("\t\t{\n");

            sb.Append(
                "\t\t\tGrpcServiceMgrComponent grpcMgr = Stage.Instance.GetComponent<GrpcServiceMgrComponent>();\n");
            sb.Append("\t\t\tif (grpcMgr == null)\n");
            sb.Append("\t\t\t{\n");
            sb.Append("\t\t\t\treturn;\n");
            sb.Append("\t\t\t}\n");
            sb.Append("\n");
            sb.Append("\t\t\ttry\n");
            sb.Append("\t\t\t{\n");
            sb.Append($"\t\t\t\tvar response = await GrpcClient.{asyncFuncName}(req);\n");
            sb.Append("\n");
            sb.Append("\t\t\t\tgrpcMgr.GrpcBack(nGrpcID, response, null);\n");
            sb.Append("\t\t\t}\n");

            sb.Append("\t\t\tcatch (Exception e)\n");
            sb.Append("\t\t\t{\n");
            sb.Append("\t\t\t\tgrpcMgr.GrpcBack(nGrpcID, null, e);\n");
            sb.Append("\t\t\t}\n");

            sb.Append("\t\t}\n");

            sb.Append("\n");
        }
        
        private static void GenGrpcFunc(StringBuilder sb, string funcName, string requestMsgName, string replyName, bool isServer)
        {
            string asyncFuncName = funcName + "Async";
            
            if (!isServer)
            {
                //先写外部调用, 使用Service 时不提供外部调用接口
                sb.Append($"\t\tpublic async ATask<{replyName}> {asyncFuncName}({requestMsgName} req)\n");
                sb.Append("\t\t{\n");
                sb.Append(
                    "\t\t\tGrpcServiceMgrComponent grpcMgr = Stage.Instance.GetComponent<GrpcServiceMgrComponent>();\n");
                sb.Append("\t\t\tif (grpcMgr == null) \n");
                sb.Append("\t\t\t{\n");
                sb.Append("\t\t\t\treturn null;\n");
                sb.Append("\t\t\t}\n");
                sb.Append("\n");
                sb.Append("\t\t\tvar grpcInfo = grpcMgr.AddGrpcInfo(req);\n");
                sb.Append("\n");
                sb.Append($"\t\t\t{funcName}_Continue(req, grpcInfo.CurRpcID).Coroutine();\n");
                sb.Append($"\t\t\treturn await grpcInfo.Tcs as {replyName};\n");
                sb.Append("\t\t}\n");
                sb.Append("\n");
            }
            
            //再写Continue
            sb.Append($"\t\tprivate async ATask {funcName}_Continue({requestMsgName} req, int nGrpcID)\n");
            sb.Append("\t\t{\n");

            if (!isServer)
            {
                sb.Append(
                    "\t\t\tGrpcServiceMgrComponent grpcMgr = Stage.Instance.GetComponent<GrpcServiceMgrComponent>();\n");
                sb.Append("\t\t\tif (grpcMgr == null)\n");
                sb.Append("\t\t\t{\n");
                sb.Append("\t\t\t\treturn;\n");
                sb.Append("\t\t\t}\n");
            }
            else
            {
                sb.Append(
                    "\t\t\tService service = ServiceManager.Instance.GetService(ServiceID.GRPC);\n");
                sb.Append("\t\t\tif (service == null) \n");
                sb.Append("\t\t\t{\n");
                sb.Append("\t\t\t\treturn;\n");
                sb.Append("\t\t\t}\n");
                sb.Append("\n");
                sb.Append(
                    "\t\t\tGrpcServiceMgrComponent grpcMgr = service.GetComponent<GrpcServiceMgrComponent>();\n");
                sb.Append("\t\t\tif (grpcMgr == null) \n");
                sb.Append("\t\t\t{\n");
                sb.Append("\t\t\t\treturn;\n");
                sb.Append("\t\t\t}\n");
            }

            sb.Append("\n");
            sb.Append("\t\t\ttry\n");
            sb.Append("\t\t\t{\n");
            sb.Append($"\t\t\t\tvar response = await GrpcClient.{asyncFuncName}(req);\n");
            sb.Append("\n");
            sb.Append("\t\t\t\tgrpcMgr.GrpcBack(nGrpcID, response, null);\n");
            sb.Append("\t\t\t}\n");

            sb.Append("\t\t\tcatch (Exception e)\n");
            sb.Append("\t\t\t{\n");
            sb.Append("\t\t\t\tgrpcMgr.GrpcBack(nGrpcID, null, e);\n");
            sb.Append("\t\t\t}\n");

            sb.Append("\t\t}\n");

            sb.Append("\n");
        }

        private static void GenerateCS(StringBuilder sb, string path, string fileName)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string csPath = Path.Combine(path, Path.GetFileNameWithoutExtension(fileName) + ".cs");
            using FileStream txt = new FileStream(csPath, FileMode.Create, FileAccess.ReadWrite);
            using StreamWriter sw = new StreamWriter(txt);
            sw.Write(sb.ToString());
        }
        
        private static void GenServiceRequestAsyncFunc(StringBuilder sb, List<string> funcNameList,
            List<string> requestMsgNameList, bool isServer)
        {
            if (!isServer)
            {
                return;
            }
            sb.Append($"\t\tpublic async ATask<Google.Protobuf.IMessage> ServiceRequestAsync(Google.Protobuf.IMessage req, string functionName)\n");
            sb.Append("\t\t{\n");
            sb.Append(
                "\t\t\tService service = ServiceManager.Instance.GetService(ServiceID.GRPC);\n");
            sb.Append("\t\t\tif (service == null) \n");
            sb.Append("\t\t\t{\n");
            sb.Append("\t\t\t\treturn null;\n");
            sb.Append("\t\t\t}\n");
            sb.Append("\n");
            sb.Append(
                "\t\t\tGrpcServiceMgrComponent grpcMgr = service.GetComponent<GrpcServiceMgrComponent>();\n");
            sb.Append("\t\t\tif (grpcMgr == null) \n");
            sb.Append("\t\t\t{\n");
            sb.Append("\t\t\t\treturn null;\n");
            sb.Append("\t\t\t}\n");

            for (int i = 0; i < funcNameList.Count; ++i)
            {
                var funcName = funcNameList[i];
                var requestMsgName = requestMsgNameList[i];
                var name = requestMsgName.First().ToString().ToLower() + requestMsgName.Substring(1) + $"{i}";
                sb.Append($"\t\t\tif (req is {requestMsgName} {name} && functionName == \"{funcName}\")\n");
                sb.Append("\t\t\t{\n");
                sb.Append("\t\t\t\tvar grpcInfo = grpcMgr.AddGrpcInfo(req);\n");
                sb.Append($"\t\t\t\t{funcName}_Continue({name}, grpcInfo.CurRpcID).Coroutine();\n");
                sb.Append("\t\t\t\treturn await grpcInfo.Tcs;\n");
                sb.Append("\t\t\t}\n");
                sb.Append("\n");
            }
            sb.Append("\t\t\treturn null; \n");
            sb.Append("\t\t}\n");
        }
    }

#endregion

#region 拷贝proto到kratos

    public static class GenGolang
    {
        public static string protoDir = Application.dataPath + "/../Tools/KratosProto/";

        public static string outPutSrcPath = Application.dataPath + "/../../kratos/kratos/";
        //public static string genGolangFilePath = protoDir + "gameserver";
        //public static string genGolangFinalFilePath = protoDir + "gameserver/api/dotnet/";

        public static void GenAllGolangGrpc()
        {
            string[] fls = Directory.GetFiles(protoDir, "*.proto");
            foreach (string s in fls)
            {
                string fileName = Path.GetFileNameWithoutExtension(s);
                Proto2Golang(fileName);
            }
        }

        public static void Proto2Golang(string fileName)
        {
            string golangMessageOutPutPath = outPutSrcPath;
            
            string proto = Path.Combine(protoDir, $"{fileName}.proto");
            string fileContent = File.ReadAllText(proto);
            StringBuilder sb = new StringBuilder();
            foreach (string line in fileContent.Split('\n'))
            {
                string newline = line.Trim();
                if (newline.StartsWith("option go_package"))
                {
                    string pattern = @"option go_package = ""(.*?);";

                    Match match = Regex.Match(newline, pattern);
                    if (match.Success)
                    {
                        string matchStr = match.Groups[1].Value;
                        golangMessageOutPutPath = outPutSrcPath + matchStr;
                    }
                }

                if (newline.StartsWith("import "))
                {
                    if (newline.Contains("replace:"))
                    {
                        string importStr = newline.Split("replace:", StringSplitOptions.RemoveEmptyEntries)[1];
                        sb.Append($"import {importStr}\n");
                        continue;
                    }
                }
                
                sb.Append($"{newline}\n");
            }
            
            string csPath = Path.Combine(golangMessageOutPutPath, $"{fileName}.proto".ToLower());
            string dirPath = Path.GetDirectoryName(csPath);
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
            using FileStream txt = new FileStream(csPath, FileMode.Create, FileAccess.ReadWrite);
            using StreamWriter sw = new StreamWriter(txt);
            sw.Write(sb.ToString());
        }
    }

#endregion

#region 生成HTTP相关

    public static class GenHttpProto
    {
        public static string protoDir = Application.dataPath + "/../Tools/KratosProto/";
        public static string outPutSrcPath = Application.dataPath + "/../../kratos/kratos/";

        public static string clientHttpMessagePath = Application.dataPath +
                                                     "/../../../Client/GameClient/Assets/Scripts/Codes/Hotfix/Generate/Grpc/Message/";

        private static readonly char[] splitChars = { ' ', '\t' };

        public static void Proto2CS()
        {
            string[] fls = Directory.GetFiles(protoDir, "*.proto");

            foreach (string s in fls)
            {
                if (!s.EndsWith(".proto"))
                {
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(s);
                ProtoFile2CS(fileName);
            }
        }

        public static void ProtoFile2CS(string fileName)
        {
            string ns = "Aurora.Game";
            string proto = Path.Combine(protoDir, $"{fileName}.proto");

            string s = File.ReadAllText(proto);
            if (!s.Contains("//Type:Http"))
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("using Aurora.Framework;\n");
            sb.Append("using ProtoBuf;\n");
            sb.Append("using System.Collections.Generic;\n");
            sb.Append($"namespace {ns}\n");
            sb.Append("{\n");

            bool isMsgStart = false;
            bool isEnumStart = false;
            bool isHttpStart = false;
            foreach (string line in s.Split('\n'))
            {
                string newline = line.Trim();

                if (newline == "")
                {
                    continue;
                }

                if (newline.StartsWith("//Type:Http"))
                {
                    isHttpStart = true;
                    continue;
                }

                if (!isHttpStart)
                {
                    continue;
                }

                if (newline.StartsWith("//"))
                {
                    sb.Append($"\t{newline}\n");
                    continue;
                }

                if (newline.StartsWith("enum"))
                {
                    string enumName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    sb.Append($"\tpublic enum {enumName}\n");
                    isEnumStart = true;
                    continue;
                }

                if (isEnumStart)
                {
                    if (newline == "{")
                    {
                        sb.Append("\t{\n");
                        continue;
                    }

                    if (newline == "}")
                    {
                        isEnumStart = false;
                        sb.Append("\t}\n\n");
                        isHttpStart = false;
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        Proto2Kratos.EnumValue(sb, ns, newline);
                    }

                    continue;
                }

                if (newline.StartsWith("message"))
                {
                    string parentClass = "";
                    isMsgStart = true;
                    string msgName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    
                    sb.Append($"\t[ProtoContract]\n");
                    sb.Append($"\tpublic partial class {msgName}");
                    sb.Append("\n");
                    
                    continue;
                }

                if (isMsgStart)
                {
                    if (newline == "{")
                    {
                        sb.Append("\t{\n");
                        continue;
                    }

                    if (newline == "}")
                    {
                        isMsgStart = false;
                        sb.Append("\t}\n\n");
                        isHttpStart = false;
                        continue;
                    }

                    if (newline.Trim().StartsWith("//"))
                    {
                        sb.Append($"\t\t{newline}\n");
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        if (newline.StartsWith("map<"))
                        {
                            Proto2Kratos.Map(sb, ns, newline, true);
                        }
                        else if (newline.StartsWith("repeated"))
                        {
                            Proto2Kratos.Repeated(sb, ns, newline, true);
                        }
                        else
                        {
                            Proto2Kratos.Members(sb, newline, true, true);
                        }
                    }
                }
            }

            sb.Append("}\n");

            GenerateCS(sb, clientHttpMessagePath, proto);
        }

        private static void GenerateCS(StringBuilder sb, string path, string proto)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string csPath = Path.Combine(path, Path.GetFileNameWithoutExtension(proto) + "_Http.cs");
            using FileStream txt = new FileStream(csPath, FileMode.Create, FileAccess.ReadWrite);
            using StreamWriter sw = new StreamWriter(txt);
            sw.Write(sb.ToString());
        }
    }

#endregion

#region 生成WebSocket相关

    public static class GenWebsocketProto
    {
        public static string protoDir = Application.dataPath + "/../Tools/KratosProto";

        public static string clientWebSocketMsgPath =
            Application.dataPath + "/Scripts/Codes/Hotfix/Generate/WebSocket/";

        public static string serverWebSocketMsgPath =
            Application.dataPath + "/../../../Server/Code/Src/Common/Generate/WebSocket/";

        private static readonly char[] splitChars = { ' ', '\t' };
        private static string lastAttributeStr;

        public static void Proto2ClientWebSc()
        {
            if (!Directory.Exists(clientWebSocketMsgPath))
            {
                Directory.CreateDirectory(clientWebSocketMsgPath);
            }

            string[] fls = Directory.GetFiles(protoDir, "*.proto");
            foreach (string s in fls)
            {
                string fileName = Path.GetFileNameWithoutExtension(s);
                ProtoFile2ClientCS(fileName);
            }
        }

        public static void ProtoFile2ClientCS(string fileName)
        {
            string ns = "Aurora.Game";
            string proto = Path.Combine(protoDir, $"{fileName}.proto");

            string s = File.ReadAllText(proto);
            if (!s.Contains("//Type:ClientWebSocket"))
            {
                return;
            }

            string msgCacheName = "";
            string msgCacheID = "";

            StringBuilder sb = new StringBuilder();
            sb.Append("using Aurora.Framework;\n");
            sb.Append("using ProtoBuf;\n");
            sb.Append("using System.Collections.Generic;\n");
            sb.Append($"namespace {ns}\n");
            sb.Append("{\n");

            bool isMsgStart = false;
            bool isEnumStart = false;
            bool isWebScStart = false;
            foreach (string line in s.Split('\n'))
            {
                string newline = line.Trim();

                if (newline == "")
                {
                    continue;
                }

                if (newline.StartsWith("//Type:ClientWebSocket"))
                {
                    isWebScStart = true;
                    continue;
                }

                if (!isWebScStart)
                {
                    continue;
                }
                
                if (newline.StartsWith("enum"))
                {
                    string enumName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    sb.Append($"\tpublic enum {enumName}\n");
                    isEnumStart = true;
                    continue;
                }

                if (isEnumStart)
                {
                    if (newline == "{")
                    {
                        sb.Append("\t{\n");
                        continue;
                    }

                    if (newline == "}")
                    {
                        isEnumStart = false;
                        isWebScStart = false;
                        sb.Append("\t}\n\n");
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        Proto2Kratos.EnumValue(sb, ns, newline);
                    }

                    continue;
                }

                if (newline.StartsWith("//WebSocketMessageIDWebSc"))
                {
                    string msgID = line.Split(".")[1].TrimEnd('\r', '\n');
                    msgCacheID = "WebSocketMessageIDWebSc." + msgID;
                    lastAttributeStr = "(int)WebSocketMessageIDWebSc." + msgID;
                    continue;
                }

                if (newline.StartsWith("message"))
                {
                    string parentClass = (string.IsNullOrEmpty(lastAttributeStr)) ? null : "WebSocketMessage";
                    isMsgStart = true;
                    string msgName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    msgCacheName = msgName;
                    string[] ss = newline.Split(new[] { "//" }, StringSplitOptions.RemoveEmptyEntries);
                    if (ss.Length == 2)
                    {
                        parentClass = ss[1].Trim();
                    }

                    sb.Append($"\t[ProtoContract]\n");
                    if (parentClass == "WebSocketMessage")
                    {
                        sb.Append($"\t[WebSocketMsg(typeof({msgName}), " + lastAttributeStr + ")]\n");
                    }

                    sb.Append($"\tpublic partial class {msgName}");

                    if (!string.IsNullOrEmpty(parentClass))
                    {
                        sb.Append($": {parentClass}\n");
                    }
                    else
                    {
                        sb.Append("\n");
                    }

                    continue;
                }

                if (isMsgStart)
                {
                    if (newline == "{")
                    {
                        sb.Append("\t{\n");
                        continue;
                    }

                    if (newline == "}")
                    {
                        isMsgStart = false;
                        isWebScStart = false;

                        if (!string.IsNullOrEmpty(lastAttributeStr))
                        {
                            sb.Append(
                                $"\t\tpublic override WebSocketMessageIDWebSc GetMessageID() => {msgCacheID};\n");
                        }

                        lastAttributeStr = "";
                        sb.Append("\t}\n\n");
                        continue;
                    }

                    if (newline.Trim().StartsWith("//"))
                    {
                        sb.Append($"{newline}\n");
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        if (newline.StartsWith("map<"))
                        {
                            Proto2Kratos.Map(sb, ns, newline, true);
                        }
                        else if (newline.StartsWith("repeated"))
                        {
                            Proto2Kratos.Repeated(sb, ns, newline, true);
                        }
                        else
                        {
                            Proto2Kratos.Members(sb, newline, true, true);
                        }
                    }
                }
            }

            sb.Append("}\n");

            GenerateCS(sb, clientWebSocketMsgPath, proto);
        }

        private static void GenerateCS(StringBuilder sb, string path, string proto)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string csPath = Path.Combine(path, Path.GetFileNameWithoutExtension(proto) + "_WebSc.cs");
            using FileStream txt = new FileStream(csPath, FileMode.Create, FileAccess.ReadWrite);
            using StreamWriter sw = new StreamWriter(txt);
            sw.Write(sb.ToString());
        }

        public static void Proto2ServerWebSc()
        {
            if (!Directory.Exists(serverWebSocketMsgPath))
            {
                Directory.CreateDirectory(serverWebSocketMsgPath);
            }

            string[] fls = Directory.GetFiles(protoDir, "*.proto");
            foreach (string s in fls)
            {
                string fileName = Path.GetFileNameWithoutExtension(s);
                ProtoFile2ServerCS(fileName);
            }
        }

        public static void ProtoFile2ServerCS(string fileName)
        {
            string ns = "Aurora.Game";
            string proto = Path.Combine(protoDir, $"{fileName}.proto");

            string s = File.ReadAllText(proto);
            if (!s.Contains("//Type:ServerWebSocket"))
            {
                return;
            }

            string msgCacheName = "";
            string msgCacheID = "";

            StringBuilder sb = new StringBuilder();
            sb.Append("using Aurora.Framework;\n");
            sb.Append("using ProtoBuf;\n");
            sb.Append("using System.Collections.Generic;\n");
            sb.Append($"namespace {ns}\n");
            sb.Append("{\n");

            bool isMsgStart = false;
            bool isEnumStart = false;
            bool isWebScStart = false;
            foreach (string line in s.Split('\n'))
            {
                string newline = line.Trim();

                if (newline == "")
                {
                    continue;
                }

                if (newline.StartsWith("//Type:ServerWebSocket"))
                {
                    isWebScStart = true;
                    continue;
                }

                if (!isWebScStart)
                {
                    continue;
                }

                if (newline.StartsWith("enum"))
                {
                    string enumName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    sb.Append($"\tpublic enum {enumName}\n");
                    isEnumStart = true;
                    continue;
                }

                if (isEnumStart)
                {
                    if (newline == "{")
                    {
                        sb.Append("\t{\n");
                        continue;
                    }

                    if (newline == "}")
                    {
                        isEnumStart = false;
                        isWebScStart = false;
                        sb.Append("\t}\n\n");
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        Proto2Kratos.EnumValue(sb, ns, newline);
                    }

                    continue;
                }

                if (newline.StartsWith("//WebSocketMessageIDWebSc"))
                {
                    string msgID = line.Split(".")[1].TrimEnd('\r', '\n');
                    msgCacheID = "WebSocketMessageIDWebSc." + msgID;
                    lastAttributeStr = "(int)WebSocketMessageIDWebSc." + msgID;
                    continue;
                }

                if (newline.StartsWith("message"))
                {
                    string parentClass = null;  //(string.IsNullOrEmpty(lastAttributeStr)) ? null : "WebSocketMessage";
                    isMsgStart = true;
                    string msgName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    msgCacheName = msgName;
                    string[] ss = newline.Split(new[] { "//" }, StringSplitOptions.RemoveEmptyEntries);
                    if (ss.Length == 2)
                    {
                        parentClass = ss[1].Trim();
                    }

                    sb.Append($"\t[ProtoContract]\n");
                    //if (parentClass == "WebSocketMessage")
                    //{
                        //sb.Append($"\t[WebSocketMsg(typeof({msgName}), " + lastAttributeStr + ")]\n");
                    //}

                    sb.Append($"\tpublic partial class {msgName}");

                    if (!string.IsNullOrEmpty(parentClass))
                    {
                        sb.Append($": {parentClass}\n");
                    }
                    else
                    {
                        sb.Append("\n");
                    }

                    continue;
                }

                if (isMsgStart)
                {
                    if (newline == "{")
                    {
                        sb.Append("\t{\n");
                        continue;
                    }

                    if (newline == "}")
                    {
                        isMsgStart = false;
                        isWebScStart = false;

                        if (!string.IsNullOrEmpty(lastAttributeStr))
                        {
                            //sb.Append(
                            //    $"\t\tpublic override WebSocketMessageIDWebSc GetMessageID() => {msgCacheID};\n");
                        }

                        lastAttributeStr = "";
                        sb.Append("\t}\n\n");
                        continue;
                    }

                    if (newline.Trim().StartsWith("//"))
                    {
                        sb.Append($"{newline}\n");
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        if (newline.StartsWith("map<"))
                        {
                            Proto2Kratos.Map(sb, ns, newline, true);
                        }
                        else if (newline.StartsWith("repeated"))
                        {
                            Proto2Kratos.Repeated(sb, ns, newline, true);
                        }
                        else
                        {
                            Proto2Kratos.Members(sb, newline, true, true);
                        }
                    }
                }
            }

            sb.Append("}\n");

            GenerateCS(sb, serverWebSocketMsgPath, proto);
        }
    }

#endregion
    
#region 生成InnerOuter相关
    public static class GenInnerProto2CS
    {
        public static string kratosProtoDir = Application.dataPath + "/../Tools/KratosProto/";
        public static string clientMessagePath = Application.dataPath + "/Scripts/Codes/Hotfix/Generate/Message/";
        public static string serverMessagePath = Application.dataPath + "/../../../Server/Code/Src/Common/Generate/Message/";
        private static readonly char[] splitChars = { ' ', '\t' };

        private static int innerMsgID = MessageRangeDefine.KratosInnerMin;
        private static int outerMsgID = MessageRangeDefine.KratosOuterMin;

        public static void Proto2CS()
        {
            string[] fls = Directory.GetFiles(kratosProtoDir, "*proto");
            foreach (string s in fls)
            {
                if (!s.EndsWith(".proto"))
                {
                    continue;
                }
                string fileName = Path.GetFileNameWithoutExtension(s);
                GenProto( true);
                GenProto( false);
            }
        }

        public static void GenProto(bool inner)
        {
            innerMsgID = MessageRangeDefine.KratosInnerMin;
            outerMsgID = MessageRangeDefine.KratosOuterMin;
            
            string[] fls = Directory.GetFiles(kratosProtoDir, "*proto");
            string allStream = "";
            foreach (string f in fls)
            {
                if (!f.EndsWith(".proto"))
                {
                    continue;
                }
                
                string fileName = Path.GetFileNameWithoutExtension(f);
                string proto = Path.Combine(kratosProtoDir, $"{fileName}.proto");
                
                string s = File.ReadAllText(proto);
                if (inner && !s.Contains("//Type:Inner"))
                {
                    continue;
                }
                
                if(!inner && !s.Contains("//Type:Outer"))
                {
                    continue;
                }

                allStream += s;
            }

            if (allStream == "")
            {
                return;
            }


            string ns = "Aurora.Game";
            
            StringBuilder sb = new StringBuilder();
            sb.Append("using Aurora.Framework;\n");
            sb.Append("using ProtoBuf;\n");
            sb.Append("using System.Collections.Generic;\n");
            sb.Append($"namespace {ns}\n");
            sb.Append("{\n");
            
            GenKratosProto(sb, allStream, inner);
            
            sb.Append("}\n");

            if (inner)
            {
                GenerateCS(sb, serverMessagePath, "Kratos", "InnerMessage_");
            }
            else
            {
                GenerateCS(sb, clientMessagePath, "Kratos", "OuterMessage_");
                GenerateCS(sb, serverMessagePath, "Kratos", "OuterMessage_");
            }
        }
        
        public static void GenKratosProto(StringBuilder sb, string sss, bool inner)
        {
            string ns = "Aurora.Game";
            
            bool isMsgStart = false;
            bool isEnumStart = false;
            bool isProtoStart = false;
            string msgTarget = "";
            bool isIResponse = false;
            foreach (string line in sss.Split('\n'))
            {
                string newline = line.Trim();

                if (newline == "")
                {
                    continue;
                }
                
                if ((inner && newline.StartsWith("//Type:Inner")) 
                    || (!inner && newline.StartsWith("//Type:Outer")))
                {
                    isProtoStart = true;
                    msgTarget = "";
                    isIResponse = false;
                    continue;
                }

                if (!isProtoStart)
                {
                    continue;
                }

                if (newline.StartsWith("//Response"))
                {
                    string responseType = line.Split(" ")[1].TrimEnd('\r', '\n');
                    sb.Append($"\t[ResponseType(typeof({responseType}))]\n");
                    continue;
                }
                
                if (newline.StartsWith("//ID"))
                {
                    //string msgID = line.Split(" ")[1].TrimEnd('\r', '\n');
                    //sb.Append($"\t[MessageID({msgID})]\n");
                    continue;
                }
                
                if (newline.StartsWith("//Target:"))
                {
                    msgTarget = newline.Split(":")[1].TrimEnd('\r', '\n');
                    continue;
                }

                if (newline.StartsWith("//"))
                {
                    sb.Append($"{newline}\n");
                    continue;
                }

                if (newline.StartsWith("enum"))
                {
                    string enumName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    sb.Append($"\tpublic enum {enumName}\n");
                    isEnumStart = true;
                    continue;
                }
                if (isEnumStart)
                {
                    if (newline == "{")
                    {
                        sb.Append("\t{\n");
                        continue;
                    }

                    if (newline == "}")
                    {
                        isEnumStart = false;
                        isProtoStart = false;
                        sb.Append("\t}\n\n");
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        EnumValue(sb, ns, newline);
                    }
                    continue;
                }
                
                if (newline.StartsWith("message"))
                {
                    //先把ID自动生成
                    if (inner)
                    {
                        sb.Append($"\t[MessageID({innerMsgID})]\n");
                        innerMsgID++;
                    }
                    else
                    {
                        sb.Append($"\t[MessageID({outerMsgID})]\n");
                        outerMsgID++;
                    }
                    
                    string parentClass = "";
                    isMsgStart = true;
                    string msgName = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries)[1];
                    if (msgTarget != "")
                    {
                        msgName = msgTarget + "_" + msgName;
                    }
                    string[] ss = newline.Split(new[] { "//" }, StringSplitOptions.RemoveEmptyEntries);

                    if (ss.Length == 2)
                    {
                        parentClass = ss[1].Trim();
                    }
                    //解析msgName，得到目的地服务器
                    MessageTarget target = GetTarget(msgName);
                    if (target == MessageTarget.None)
                    {
                        Debug.LogWarning($"消息Target定义错误，未找到对应服务类型！消息名称 = {msgName}");
                    }
                    sb.Append($"\t[Target(MessageTarget.{target.ToString()})]\n");
                    if (!string.IsNullOrEmpty(parentClass))
                    {
                        sb.Append($"\t[MessageType(MessageClass.{parentClass})]\n");
                    }
                    sb.Append($"\t[ProtoContract]\n");
                    sb.Append($"\tpublic partial class {msgName}");
                    //if (parentClass == "IActorMessage" || parentClass == "IActorRequest" || parentClass == "IActorResponse")
                    //{
                    //    sb.Append($": {parentClass}\n");
                    //}
                    //else
                    if (parentClass != "")
                    {
                        sb.Append($": {parentClass}\n");
                    }
                    else
                    {
                        sb.Append("\n");
                    }

                    if (parentClass == "IResponse")
                    {
                        isIResponse = true;
                    }

                    continue;
                }

                if (isMsgStart)
                {
                    if (newline == "{")
                    {
                        sb.Append("\t{\n");

                        if (isIResponse)
                        {
                            Members(sb, "int32 RpcID = 90;", true);
                            Members(sb, "int32 Error = 91;", true);
                            Members(sb, "string Message = 92;", true);
                            Members(sb, "bool Replyed = 93;;", true);
                        }
                        continue;
                    }

                    if (newline == "}")
                    {
                        isMsgStart = false;
                        isProtoStart = false;
                        sb.Append("\t}\n\n");
                        continue;
                    }

                    if (newline.Trim().StartsWith("//"))
                    {
                        sb.Append($"{newline}\n");
                        continue;
                    }

                    if (newline.Trim() != "" && newline != "}")
                    {
                        if (newline.StartsWith("map<"))
                        {
                            Map(sb, ns, newline);
                        }
                        else if (newline.StartsWith("repeated"))
                        {
                            Repeated(sb, ns, newline);
                        }
                        else
                        {
                            Members(sb, newline, true);
                        }
                    }
                }
            }
        }

        private static void GenerateCS(StringBuilder sb, string path, string proto, string prefix = "")
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string csPath = Path.Combine(path, prefix + Path.GetFileNameWithoutExtension(proto) + ".cs");
            using FileStream txt = new FileStream(csPath, FileMode.Create, FileAccess.ReadWrite);
            using StreamWriter sw = new StreamWriter(txt);
            sw.Write(sb.ToString());
        }

        private static void Map(StringBuilder sb, string ns, string newline)
        {
            int start = newline.IndexOf("<") + 1;
            int end = newline.IndexOf(">");
            string types = newline.Substring(start, end - start);
            string[] ss = types.Split(",");
            string keyType = ConvertType(ss[0].Trim());
            string valueType = ConvertType(ss[1].Trim());
            string tail = newline.Substring(end + 1);
            ss = tail.Trim().Replace(";", "").Split(" ");
            string v = ss[0];
            string n = ss[2];

            //sb.Append("\t\t[MongoDB.Bson.Serialization.Attributes.BsonDictionaryOptions(MongoDB.Bson.Serialization.Options.DictionaryRepresentation.ArrayOfArrays)]\n");
            sb.Append($"\t\t[ProtoMember({n})]\n");
            sb.Append($"\t\tpublic Dictionary<{keyType}, {valueType}> {v} {{ get; set; }}\n");
        }

        private static void Repeated(StringBuilder sb, string ns, string newline)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);
                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string type = ss[1];
                type = ConvertType(type);
                string name = ss[2];
                int n = int.Parse(ss[4]);

                sb.Append($"\t\t[ProtoMember({n})]\n");
                sb.Append($"\t\tpublic List<{type}> {name} {{ get; set; }}\n\n");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }

        private static void EnumValue(StringBuilder sb, string ns, string newline)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);

                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string valueType = ss[0];

                valueType = ConvertType(valueType);
                string value = null;

                if (ss.Length > 1)
                {
                    value = ss[2];
                    int n = int.Parse(value);

                    sb.Append($"\t\t{valueType} = {value},\n\n");
                }
                else
                {
                    sb.Append($"\t\t{valueType},\n\n");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }

        private static string ConvertType(string type)
        {
            string typeCs = "";
            switch (type)
            {
                case "int16":
                    typeCs = "short";
                    break;
                case "int32":
                    typeCs = "int";
                    break;
                case "bytes":
                    typeCs = "byte[]";
                    break;
                case "uint32":
                    typeCs = "uint";
                    break;
                case "long":
                    typeCs = "long";
                    break;
                case "int64":
                    typeCs = "long";
                    break;
                case "uint64":
                    typeCs = "ulong";
                    break;
                case "uint16":
                    typeCs = "ushort";
                    break;
                default:
                    typeCs = type;
                    break;
            }

            return typeCs;
        }

        private static void Members(StringBuilder sb, string newline, bool isRequired)
        {
            try
            {
                int index = newline.IndexOf(";");
                newline = newline.Remove(index);
                string[] ss = newline.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);
                string type = ss[0];
                string name = ss[1];
                int n = int.Parse(ss[3]);
                string typeCs = ConvertType(type);

                sb.Append($"\t\t[ProtoMember({n})]\n");
                sb.Append($"\t\tpublic {typeCs} {name} {{ get; set; }}\n\n");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{newline}\n {e}");
            }
        }

        public static MessageTarget GetTarget(string msgName)
        {
            int begin = msgName.IndexOf('2');
            int end = msgName.IndexOf('_');
            begin += 1;
            if (begin >= end)
                return MessageTarget.None;

            string targetServer = msgName.Substring(begin, end-begin);
            targetServer = targetServer.ToLower();
            foreach (var item in Enum.GetValues(typeof(MessageTarget)))
            {
                var targetName = item.ToString();
                targetName = targetName.ToLower();

                bool theSame = true;
                for(int i = 0;i< targetServer.Length;i++)
                {
                    if(targetName[i] != targetServer[i])
                    {
                        theSame = false;
                        break;
                    }
                }
                if (theSame)
                {
                    return (MessageTarget)Enum.Parse(typeof(MessageTarget), item.ToString());
                }
            }
            return MessageTarget.None;
        }
    }
#endregion
}