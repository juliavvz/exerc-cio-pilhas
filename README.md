# Controle de Fretamento — Pilhas

Aplicação de console em Java para gerenciar os veículos, as garagens e as viagens de uma empresa de fretamento. Cada garagem utiliza uma pilha para organizar os veículos: o último a estacionar é o primeiro a sair.

## Tecnologias

- Java 17
- `Deque` para representar as pilhas das garagens

## Como executar

Na pasta principal do projeto, compile e execute:

```bash
javac -d out src/main/java/br/com/fretamento/Main.java
java -cp out br.com.fretamento.Main
```

## Funcionamento

O sistema começa com as garagens de Congonhas e Guarulhos e oito veículos, numerados de 1 a 8, com capacidade inicial para oito passageiros cada. Ao cadastrar novos veículos, é possível informar a capacidade.

Ao iniciar a jornada, os veículos são distribuídos alternadamente entre as garagens. As viagens só podem ser liberadas durante uma jornada ativa e com o veículo completamente lotado. Ao chegar ao destino, o veículo é colocado no topo da pilha da garagem.

Ao encerrar a jornada, o sistema informa a quantidade de passageiros transportados por cada veículo e limpa os registros das viagens. O cadastro de veículos e garagens só pode ser realizado com a jornada encerrada.

## Opções do menu

- Cadastrar veículo
- Cadastrar garagem
- Iniciar jornada
- Encerrar jornada
- Liberar viagem entre garagens
- Listar veículos e potencial de transporte de uma garagem
- Consultar a quantidade de viagens entre origem e destino
- Listar viagens entre origem e destino
- Consultar a quantidade de passageiros transportados entre origem e destino
- Finalizar o programa
