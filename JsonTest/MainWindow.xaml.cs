using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace JsonTest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // List 데이터 생성
            // List 데이터 생성
            List<object> sequenceItems = new List<object>
        {
            new SequenceLoopStart(1, 0),
            new SequenceLoopStart(2, 1),
            new SequenceLoopEnd(2, 0, true, 10, DateTime.Now),
            new SequenceLoopEnd(3, 0, true, 10, DateTime.Now)
        };

            // JSON 구조에 맞게 변환
            var sequence = new
            {
                Sequence = sequenceItems.ConvertAll(item =>
                {
                    if (item is SequenceLoopStart start)
                    {
                        return new
                        {
                            LoopStart = new
                            {
                                seqNo = start.SeqNo,
                                index = start.LoopIndex
                            }
                        };
                    }
                    else if (item is SequenceLoopEnd end)
                    {
                        return new
                        {
                            LoopEnd = new
                            {
                                seqNo = end.SeqNo,
                                index = end.LoopIndex,
                                isCountOpt = 1,
                                loopCount = end.LoopCount,
                                time = "1"
                            }
                        };
                    }
                    return (object)null;
                })
            };

            // JSON 문자열로 변환
            string json = JsonConvert.SerializeObject(sequence, Formatting.Indented);

            Console.WriteLine(json);    
        }

        private void TestFunc()
        {

        }
    }
    
    internal class SequenceLoopStart
    {
        public sbyte SeqNo { get; set; } // 리스트에서 번호 출력 가능?
        public string SeqType
        {
            get
            {
                return $"Loop{LoopIndex + 1} Start";
            }
        }
        public string SeqOption
        {
            get
            {
                return string.Empty;
            }
        }
        public string SeqEndCondition { get; }

        public int LoopIndex { get; set; }

        public SequenceLoopStart(sbyte seqNo, int loopIndex)
        {
            SeqNo = seqNo;
            LoopIndex = loopIndex;
        }
    }


    internal class SequenceLoopEnd 
    {
        public sbyte SeqNo { get; set; } // 리스트에서 번호 출력 가능?
        public string SeqType
        {
            get
            {
                return $"Loop{LoopIndex + 1} End";
            }
        }
        public string SeqOption
        {
            get
            {
                return string.Empty;
            }
        }
        public string SeqEndCondition
        {
            get
            {
                return $"Count: {LoopCount}";
            }
        }

        public int LoopIndex { get; set; }
        bool IsCountOpt { get; set; } // Count or Until
        public int LoopCount { get; set; }
        DateTime Time { get; set; }

        public SequenceLoopEnd(sbyte seqNo, int loopIndex, bool IscountOpt, int loopCount, DateTime time)
        {
            SeqNo = seqNo;
            LoopIndex = loopIndex;
            IsCountOpt = IscountOpt;
            LoopCount = loopCount;
            Time = time;
        }
    }
}
