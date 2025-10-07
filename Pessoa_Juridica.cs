namespace Atividade
{
    public class Pessoa_Juridica : Cliente
    {
        public string cnpj { get; set; }
        public string ie { get; set; }
        public override void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_Imposto = this.valor * 0.2f;
            this.total = this.valor + this.valor_Imposto;
        }
    }
}