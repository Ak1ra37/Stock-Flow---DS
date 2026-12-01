using System;
using System.Collections.Generic;
using System.Text;

namespace Stock_Flow.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public override string ToString()
        {
            return Nome;
        }
    }
}
