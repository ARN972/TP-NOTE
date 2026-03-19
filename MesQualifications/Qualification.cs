namespace MesQualifications
{
    public class Qualification
    {
        private int code;
        private string libelle;

        public Qualification(int codeQ, string libelle)
        {
            this.code = codeQ;
            this.libelle = libelle;
        }

        public int GetCode()
        {
            return code;
        }

        public string GetLibelle()
        {
            return libelle;
        }

        public override string ToString()
        {
            return $"{code} - {libelle}";
        }
    }
}