using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atividadeavaliativa___c____oop.Interfaces;

namespace atividadeavaliativa___c____oop.Classesbase
{
    public abstract class RotinaBase : IRotina
    {
        public string Nome { get; set; }
        public DateTime DataCriacao { get; set; }
        protected RotinaBase(string nome)
        {
            Nome = nome;
            DataCriacao = DateTime.Now;
        }
        public virtual void ExibirCabecalho()
        {
            Console.WriteLine(Nome);
        }
        public abstract void Executar();
        public virtual string ObterDescricao()
        {
            return Nome;
        }
    }
}