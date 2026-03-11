# 📄 Contract Processor

Aplicação console desenvolvida em **C# (.NET)**. O projeto simula o processamento de contratos financeiros, dividindo o valor total em parcelas com aplicação de **juros mensais** e **taxa de serviço de pagamento online** (PayPal).

---

## 💡 Conceitos abordados

Este projeto foi desenvolvido com foco nos seguintes conceitos de Orientação a Objetos:

- **Interfaces** — `IOnlinePaymentService` desacoplando o serviço de pagamento da lógica de negócio
- **Injeção de Dependência** — `ContractService` recebe o serviço via construtor
- **Encapsulamento** — `Contract` expõe as parcelas apenas como `IReadOnlyCollection`
- **Polimorfismo** — `PaypalService` implementa a interface e pode ser substituído por outro provedor


---

## 🔍 Como funciona

O fluxo principal do sistema é:

1. Um **Contrato** (`Contract`) é criado com número, data e valor total
2. O **ContractService** recebe o contrato e a quantidade de parcelas desejada
3. Para cada parcela, são calculados:
   - 💰 **Juros mensais** — `n%` ao mês (onde `n` é o número da parcela)
   - 🏦 **Taxa de serviço PayPal** — 2% sobre o valor com juros
4. Cada parcela é adicionada ao contrato com sua respectiva data e valor final

### Exemplo de cálculo (3 parcelas, contrato de R$ 600,00)

| Parcela | Valor base | Juros (n%) | Valor c/ juros | Taxa PayPal (2%) | Valor final |
|---------|-----------|------------|---------------|-----------------|-------------|
| 1       | R$ 200,00 | 1%         | R$ 202,00     | + R$ 4,04       | R$ 206,04   |
| 2       | R$ 200,00 | 2%         | R$ 204,00     | + R$ 4,08       | R$ 208,08   |
| 3       | R$ 200,00 | 3%         | R$ 206,00     | + R$ 4,12       | R$ 210,12   |

---

## 🗂️ Descrição das classes

### `Contract`
Representa um contrato financeiro. Armazena número, data, valor total e uma coleção de parcelas. A lista interna é protegida — só pode ser lida externamente via `IReadOnlyCollection`.

### `Installment`
Representa uma parcela do contrato, com data de vencimento e valor calculado.

### `IOnlinePaymentService`
Interface que define o contrato para qualquer serviço de pagamento online:
- `Interest(amount, month)` — calcula o valor com juros mensais
- `PaymentFee(amount)` — aplica a taxa do serviço

### `ContractService`
Responsável pela lógica de processamento. Divide o valor do contrato em parcelas, aplica juros e taxa via `IOnlinePaymentService`, e adiciona cada parcela ao contrato.

### `PaypalService`
Implementação concreta de `IOnlinePaymentService` usando as regras do PayPal:
- **Juros:** `n%` ao mês (n = número da parcela)
- **Taxa:** 2% sobre o valor

---

## 🚀 Como executar

### Pré-requisitos
- [.NET SDK](https://dotnet.microsoft.com/download) 8.0 ou superior

### Via terminal

```bash
# Clone o repositório
git clone https://github.com/mtpachecoo/contract-processor.git
cd contract-processor

# Restaure as dependências
dotnet restore

# Execute a aplicação
dotnet run --project ContractProcessor.csproj
```

### Via Visual Studio

1. Abra o arquivo `contract-processor.slnx` no **Visual Studio 2022+**
2. Pressione `F5` para iniciar

---

## 📚 Referência

Projeto desenvolvido durante o curso **C# COMPLETO — Programação Orientada a Objetos + Projetos** do professor [Nelio Alves](https://github.com/acenelio).

---

## 👤 Autor

**Matheus Pacheco**  
GitHub: [@mtpachecoo](https://github.com/mtpachecoo)