# Calculadora de Juros e Multas Diárias

Este projeto é uma aplicação **Windows Forms (C#)** desenvolvida para simular cálculos financeiros de boletos em atraso. O foco principal foi criar uma interface robusta, com validação de dados e feedback visual imediato para o usuário.

---

## 🎯 O Desafio

O objetivo foi desenvolver uma ferramenta que, a partir de um **valor original** e uma **data de vencimento**, calculasse os encargos devidos na data atual seguindo a regra de negócio:

* **Multa Diária:** 2,5% ao dia (juros simples)
* **Regra de Isenção:** Se a data atual for anterior ou igual ao vencimento, nenhum juros é cobrado

---

## 🚀 Destaques Técnicos

### 1. Arquitetura e Clean Code

* Separação total entre lógica e interface gráfica
* **Camada Core:** classe dedicada `CalculadoraMulta` executa o processamento matemático
* **DTO (Data Transfer Object):** objeto `DetalheCalculo` transporta os resultados (dias de atraso, valor original, juros, total) do backend para o frontend
* Tipagem forte, organização e manutenção facilitada

### 2. Robustez e Validação (Anti-Crash)

* Uso de `decimal.TryParse` para evitar erros de conversão
* Interface exibe alertas amigáveis caso o usuário insira valores inválidos
* Evita travamentos comuns em calculadoras simples

### 3. UX (Experiência do Usuário)

* Interface responde automaticamente ao resultado do cálculo
* **Status Visual:**

  * Verde → “Em dia”
  * Vermelho → “Atraso”
* Exibição da alíquota total de juros acumulada (ex.: **+55% de encargos**)
* Facilita a compreensão do impacto real do atraso

---

## 🛠️ Tecnologias Utilizadas

* **Linguagem:** C# (.NET 8.0)
* **Interface:** Windows Forms
* **Conceitos Aplicados:**

  * Orientação a Objetos
  * Tratamento de Exceções
  * Manipulação de Datas (`DateTime`)
  * Formatação monetária (`C2`)

---

## 📦 Como Executar

1. Clone este repositório
2. Abra a solução `CalculadoraJuros.sln` no **Visual Studio**
3. Pressione **F5** para executar

---

Projeto desenvolvido como demonstração de competência técnica em **desenvolvimento Desktop com .NET**.
