using System;

public class Gado
{
    public int id;
    public float leitePorSemana;
    public float alimentoPorSemana;
    public char vaiParaAbate;
    public DataNascimento nascimento;

    // auxilio da ia para criar o construtor
    public Gado(int id, float leitePorSemana, float alimentoPorSemana, char vaiParaAbate, DataNascimento nascimento)
    {
        this.id = id;
        this.leitePorSemana = leitePorSemana;
        this.alimentoPorSemana = alimentoPorSemana;
        this.vaiParaAbate = vaiParaAbate;
        this.nascimento = nascimento;
    }
}
