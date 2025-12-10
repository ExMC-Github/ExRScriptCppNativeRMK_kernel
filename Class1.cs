using System;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;

namespace ERSConverterDLL
{
    public class ERSConverter
    {
        /// <summary>
        /// 解析ERS行
        /// </summary>
        /// <param name="codeLine">代码行</param>
        /// <returns>转换后的代码行</returns>
        public static string ParseERSLine(string codeLine)
        {
            string param = "";
            int leftParenthesisIndex = codeLine.IndexOf('(');
            int rightParenthesisIndex = codeLine.IndexOf(')');

            // 提取括号内的参数
            if (leftParenthesisIndex > -1 && rightParenthesisIndex > leftParenthesisIndex)
            {
                param = codeLine.Substring(leftParenthesisIndex + 1, rightParenthesisIndex - leftParenthesisIndex - 1);
            }

            string lowerCodeLine = codeLine.ToLower();
            string trimmedLowerCodeLine = RemoveAllSpaces(lowerCodeLine);

            // 输出原始代码行（类似于易语言的标准输出）
            Console.WriteLine(codeLine);

            // 检查是否包含大括号或为空行
            if (lowerCodeLine.Contains("{") || lowerCodeLine.Contains("}") || string.IsNullOrWhiteSpace(trimmedLowerCodeLine))
            {
                return codeLine;
            }

            // 处理string声明
            if (lowerCodeLine.Contains("string "))
            {
                string content = GetContentAfterKeyword(RemoveAllSpaces(codeLine), 7);
                if (!content.EndsWith(";"))
                {
                    return "    string " + content + ";";
                }
                return "    string " + content;
            }

            // 处理return语句
            if (lowerCodeLine.Contains("return "))
            {
                string content = GetContentAfterKeyword(RemoveAllSpaces(codeLine), 7);
                if (!content.EndsWith(";"))
                {
                    return "    return " + content + ";";
                }
                return "    return " + content;
            }

            // 处理int声明
            if (lowerCodeLine.StartsWith("int "))
            {
                string content = GetContentAfterKeyword(RemoveAllSpaces(codeLine), 4);
                if (!content.EndsWith(";"))
                {
                    return "    int " + content + ";";
                }
                return "    int " + content;
            }

            // 处理import语句
            if (lowerCodeLine.StartsWith("import "))
            {
                return "#include " + GetContentAfterKeyword(RemoveAllSpaces(codeLine), 7);
            }

            // 处理注释
            if (lowerCodeLine.Contains("// "))
            {
                return "";
            }

            // 处理各种函数调用
            if (trimmedLowerCodeLine.StartsWith("print("))
            {
                return "    print(" + param + ");";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox("))
            {
                return "    msgbox(" + param + ");";
            }
            else if (trimmedLowerCodeLine.Contains("msgboxo("))
            {
                return "    msgbox(" + param + ".c_str());";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox_info("))
            {
                return "    msgbox_info(" + param + ");";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox_infoo("))
            {
                return "    msgbox_info(" + param + ".c_str());";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox_error("))
            {
                return "    msgbox_error(" + param + ");";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox_erroro("))
            {
                return "    msgbox_error(" + param + ".c_str());";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox_ask("))
            {
                return "    msgbox_ask(" + param + ");";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox_asko("))
            {
                return "    msgbox_ask(" + param + ".c_str());";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox_warn("))
            {
                return "    msgbox_warn(" + param + ");";
            }
            else if (trimmedLowerCodeLine.Contains("msgbox_warno("))
            {
                return "    msgbox_warn(" + param + ".c_str());";
            }
            else if (trimmedLowerCodeLine.Contains("systemo("))
            {
                return "    system(" + param + ".c_str());";
            }
            else if (trimmedLowerCodeLine.Contains("system("))
            {
                return "    system(" + param + ");";
            }
            else if (trimmedLowerCodeLine.Contains("remove("))
            {
                return "    remove(" + param.Replace("\\", "\\\\") + ");";
            }
            else if (trimmedLowerCodeLine.Contains("removeo("))
            {
                return "    remove(" + param.Replace("\\", "\\\\") + ".c_str());";
            }
            else if (RemoveAllSpaces(codeLine).Contains("ExRScriptInitialize("))
            {
                return "    ExRScriptInitialize(" + param + ");";
            }

            // 默认情况：添加缩进
            return "    " + codeLine;
        }

        /// <summary>
        /// 移除所有空白字符
        /// </summary>
        private static string RemoveAllSpaces(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // 使用正则表达式移除所有空白字符
            return Regex.Replace(input, @"\s", "");
        }

        /// <summary>
        /// 获取关键词后的内容
        /// </summary>
        private static string GetContentAfterKeyword(string input, int keywordLength)
        {
            if (input.Length > keywordLength)
            {
                return input.Substring(keywordLength);
            }
            return "";
        }

        /// <summary>
        /// HelloDLLTest方法
        /// </summary>
        /// <returns>返回1</returns>
        public static int HelloDLLTest()
        {
            return 1;
        }
    }

    // COM接口版本（如果需要）
    [ComVisible(true)]
    [Guid("E1B5C5A7-8A3D-4F8B-B7F3-9A1B2C3D4E5F")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IERSConverter
    {
        [DispId(1)]
        string ParseERSLine(string codeLine);

        [DispId(2)]
        int HelloDLLTest();
    }

    [ComVisible(true)]
    [Guid("F2C6D7E8-9B4E-4A9C-A8B2-1C3D4E5F6A7B")]
    [ClassInterface(ClassInterfaceType.None)]
    [ProgId("ERSConverterDLL.ERSConverter")]
    public class ERSConverterCOM : IERSConverter
    {
        public string ParseERSLine(string codeLine)
        {
            return ERSConverter.ParseERSLine(codeLine);
        }

        public int HelloDLLTest()
        {
            return ERSConverter.HelloDLLTest();
        }
    }
}