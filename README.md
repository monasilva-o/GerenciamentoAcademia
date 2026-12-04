# Gerenciamento de Academia

Sistema em C# (Windows Forms) para gerenciar alunos, planos, matrículas e instrutores de uma academia, feito como trabalho final de Programação I.

## Objetivo

Praticar Programação Orientada a Objetos com uma aplicação funcional, com interface gráfica e cadastro de informações.

## Principais funcionalidades

- Cadastro de alunos (nome, CPF, telefone e objetivo)
- Objetivo escolhido em uma lista padrão: Aeróbico, Condicionamento físico, Emagrecimento, Hipertrofia, Mobilidade e Reabilitação
- Escolha do plano (Mensal, Trimestral ou Anual): ao cadastrar, o sistema cria a matrícula do aluno
- Cada aluno é vinculado a um instrutor responsável
- Consulta dos alunos cadastrados em uma lista, com o plano e o instrutor de cada um
- Tela de listagem em tabela, com filtro e ordenação por objetivo
- Alteração dos dados do aluno, do plano e do instrutor
- Exclusão de alunos com confirmação: a matrícula não é apagada, apenas cancelada, mantendo o histórico
- Validação de dados com mensagens ao usuário: CPF com 11 números e sem repetição, telefone (opcional) com 10 ou 11 números, objetivo, plano e instrutor obrigatórios


## Conceitos de POO aplicados

- **Classes e objetos:** Pessoa, Aluno, Instrutor, Plano e Matricula
- **Encapsulamento:** atributos privados com propriedades (get/set com validação)
- **Herança:** Aluno e Instrutor herdam de Pessoa
- **Polimorfismo:** ObterResumo() tem um comportamento diferente em cada subclasse
- **Classe abstrata:** Pessoa
- **Composição:** uma Matricula é formada por um Aluno e um Plano, e um Aluno tem um Instrutor
- **Coleções:** `List<Aluno>` e `List<Matricula>`
- **Tratamento de exceções:** try/catch com ArgumentException

## Como executar

1. Instale o Visual Studio com a carga de trabalho "Desenvolvimento para desktop com .NET".
2. Clone este repositório ou baixe o ZIP pelo botão Code do GitHub.
3. Abra o arquivo `GerenciamentoAcademia.sln`.
4. Aperte F5 (ou o botão verde de iniciar) para executar.

## Observações

- Os dados ficam guardados em memória (listas), por isso são perdidos ao fechar o programa. Não foi utilizado banco de dados.
- Os planos e os instrutores são fixos, criados pelo próprio sistema. Não há tela de cadastro para eles.