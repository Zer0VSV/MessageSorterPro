using System;
using System.Collections.Generic;
using System.Text;

namespace MessageSorterPro.Models
{
    public class Message
    {
        public string Text { get; set; }
        public string Sender { get; set; }
        public DateTime Date { get; set; }
        public int TextLength => Text.Length;
    }
}
