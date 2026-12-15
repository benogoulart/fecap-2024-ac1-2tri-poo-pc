using System;

public class PC {
    // Propriedades
    string Modelo;
    int Ram = 8;
    int SSD = 512;
    double CpuClock;
    bool EstaLigado = false;
    bool VideoDedicado = true;

    // Constructor
    public PC(string modelo, double cpuClock) {
        this.Modelo = modelo;
        this.CpuClock = cpuClock;
    }

    // Metodos
    public void Ligar() {
        EstaLigado = true;
        Console.WriteLine("PC está ligado!");
    }

    public void Desligar() {
        EstaLigado = false;
        Console.WriteLine("PC está desligado!");
    }
}