# Exercício proposto de tratamento de exceções

Módulo 10 do curso de C# do Nélio Alves.

O programa lê os dados de uma conta e solicita um saque. A classe `Account` lança `DomainExceptions` quando o valor ultrapassa o limite de saque ou o saldo disponível. O programa principal captura essas exceções e trata erros de formato separadamente.

## Execução

Com o SDK do .NET 10 instalado, execute nesta pasta o comando abaixo. Use ponto como separador decimal.

```sh
dotnet run --project "Proposto Excecao/Proposto Excecao.csproj"
```

## Exemplos para testar

Execute o programa uma vez para cada linha.

| Saldo inicial | Limite | Saque | Resultado esperado |
| ---: | ---: | ---: | --- |
| 500 | 300 | 200 | Novo saldo de 300 |
| 500 | 300 | 350 | Limite excedido |
| 100 | 300 | 150 | Saldo insuficiente |

A versão atual ainda aceita saques negativos, que aumentam o saldo.
