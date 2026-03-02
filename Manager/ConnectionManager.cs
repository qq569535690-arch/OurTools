using AutoEPLAN.Extension;
using AutoEPLAN.Service;
using Eplan.EplApi.Base;
using Eplan.EplApi.DataModel;
using OurTools.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OurTools.Manager
{
    public class ConnectionManager
    {
        public List<ConnectionItem> GetConnectionList(Project project)
        {
            if (project == null) return new List<ConnectionItem>();
            List<ConnectionItem> lists = new List<ConnectionItem>();
            Connection[] connections = ConnectService.ProjectConnections(project);
            if (connections.Length > 0)
            {
                using (var progress = new Progress("SimpleProgress"))
                {
                    progress.SetAllowCancel(false);
                    progress.SetAskOnCancel(false);
                    progress.SetTitle("读取连接数据");
                    progress.ShowImmediately();
                    var progressPartInPercentage = 100.0 / connections.Length;
                    var nIteration = 0;
                    foreach (var item in connections)
                    {
                        nIteration++;
                        progress.BeginPart(progressPartInPercentage, $"连接：{nIteration}");
                        ConnectionItem connection = new ConnectionItem();
                        string Source = item.Properties[Properties.Connection.CONNECTION_SOURCE].GetValue();
                        string Target = item.Properties[Properties.Connection.CONNECTION_DESTINATION].GetValue();
                        string sourceName = ExtensionChar.GetTargetSubstring(Source, '-', ':');
                        string sourcePoint = ExtensionChar.GetSubstringByChar(Source, false, ':');
                        string targetName = ExtensionChar.GetTargetSubstring(Target, '-', ':');
                        string targetPoint = ExtensionChar.GetSubstringByChar(Target, false, ':');
                        string Dia = item.Properties[Properties.Connection.CONNECTION_WIRECROSSSECTION].GetValue();
                        string cor = item.Properties[Properties.Connection.CONNECTION_WIRENUMBER].GetValue();
                        string Location = item.Properties[Properties.Connection.INSTANCE_FULLPLACEMENTLOCATION].GetValue() ;
                        connection.SourseCode = sourceName;
                        connection.SourseNo = sourcePoint;
                        connection.TargetCode = targetName;
                        connection.TargetNo = targetPoint;
                        connection.Diameter = Dia;
                        connection.Color = cor;
                        connection.WireNo = item.Properties[Properties.Connection.CONNECTION_DESIGNATION].GetValue();
                        connection.Location = Location;
                        lists.Add(connection);
                        progress.EndPart();
                    }
                    progress.EndPart(true);
                }
            }
            lists.Sort((x, y) =>
            {
                double? xDiamNum = ExtractFirstNumber(x.Diameter);
                double? yDiamNum = ExtractFirstNumber(y.Diameter);
                int diamCompare = CompareDiameterNumber(xDiamNum, yDiamNum);
                if (diamCompare != 0)
                {
                    return diamCompare;
                }
                return CompareSourseCode(x.SourseCode, y.SourseCode);
            });
            return lists;
        }
        private double? ExtractFirstNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }
            int startIndex = -1;
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (char.IsDigit(c) || c == '.')
                {
                    startIndex = i;
                    break;
                }
            }
            if (startIndex == -1)
            {
                return null;
            }
            int endIndex = startIndex;
            while (endIndex < input.Length)
            {
                char c = input[endIndex];
                if (char.IsDigit(c) || c == '.')
                {
                    endIndex++;
                }
                else
                {
                    break;
                }
            }
            string numStr = input.Substring(startIndex, endIndex - startIndex);
            if (double.TryParse(numStr, out double num))
            {
                return num;
            }
            else
            {
                return null;
            }
        }
        private int CompareDiameterNumber(double? xNum, double? yNum)
        {
            if (xNum.HasValue && yNum.HasValue)
            {
                return xNum.Value.CompareTo(yNum.Value); 
            }
            else if (xNum.HasValue && !yNum.HasValue)
            {
                return -1; 
            }
            else if (!xNum.HasValue && yNum.HasValue)
            {
                return 1; 
            }
            else
            {
                return 0;
            }
        }
        private int CompareSourseCode(string a, string b)
        {
            if (string.IsNullOrWhiteSpace(a) && string.IsNullOrWhiteSpace(b))
            {
                return 0;
            }
            if (string.IsNullOrWhiteSpace(a))
            {
                return 1;
            }
            if (string.IsNullOrWhiteSpace(b))
            {
                return -1;
            }

            long aNum;
            string aRemaining;
            ExtractStartNumberAndRemaining(a, out aNum, out aRemaining);
            long bNum;
            string bRemaining;
            ExtractStartNumberAndRemaining(b, out bNum, out bRemaining);

            bool aHasNum = aNum != long.MinValue; 
            bool bHasNum = bNum != long.MinValue;

            if (aHasNum && bHasNum)
            {
                int numCompare = aNum.CompareTo(bNum);
                if (numCompare != 0)
                {
                    return numCompare; 
                }
                return string.Compare(aRemaining, bRemaining, StringComparison.OrdinalIgnoreCase);
            }

            if (aHasNum && !bHasNum)
            {
                return -1;
            }

            if (!aHasNum && bHasNum)
            {
                return 1;
            }

            return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        }
        private void ExtractStartNumberAndRemaining(string input, out long startNum, out string remaining)
        {
            startNum = long.MinValue;
            remaining = string.Empty;

            if (string.IsNullOrWhiteSpace(input))
            {
                return;
            }

            int numEndIndex = 0;
            while (numEndIndex < input.Length && char.IsDigit(input[numEndIndex]))
            {
                numEndIndex++;
            }

            string numStr = input.Substring(0, numEndIndex);
            if (numStr.Length > 0 && long.TryParse(numStr, out long n))
            {
                startNum = n;
            }

            remaining = input.Substring(numEndIndex);
        }
    }
}
