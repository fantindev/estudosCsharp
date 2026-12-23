# Cálculo de impostos com classes abstratas

Exercício de fixação do módulo 9 do curso de C# do Nélio Alves.

O programa lê os dados de pessoas físicas e empresas, exibe o imposto de cada contribuinte e soma os valores. A classe abstrata `Contribuiters` define o método `Taxes()`. Cada subclasse implementa sua própria regra de cálculo.

## Como executar

Com o SDK do .NET 10 instalado, execute nesta pasta o comando abaixo.

```sh
dotnet run --project "Exercicio proposto abtrato/Exercicio proposto abtrato.csproj"
```

Use `i` para pessoa física e `c` para empresa. Digite valores decimais com ponto.

## Exemplo para conferir o cálculo

Pelas regras do exercício, uma pessoa com renda anual de 30000 e gastos de saúde de 1000 paga 7000. Uma empresa com renda de 50000 e 12 funcionários paga 7000. O total esperado é 14000.

