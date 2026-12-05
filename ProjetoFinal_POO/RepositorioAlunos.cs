using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ProjetoFinal_POO
{
    public static class RepositorioAlunos
    {
        private static readonly string CaminhoArquivo = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "alunos_nextfit.xml"
        );

        public static List<Aluno> Carregar()
        {
            if (!File.Exists(CaminhoArquivo))
                return new List<Aluno>();

            XmlSerializer serializer = new XmlSerializer(typeof(List<Aluno>));
            using (FileStream fs = new FileStream(CaminhoArquivo, FileMode.Open))
            {
                return (List<Aluno>)serializer.Deserialize(fs);
            }
        }

        public static void SalvarLista(List<Aluno> alunos)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Aluno>));
            using (FileStream fs = new FileStream(CaminhoArquivo, FileMode.Create))
            {
                serializer.Serialize(fs, alunos);
            }
        }
    }
}
