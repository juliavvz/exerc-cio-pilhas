import java.util.*;

public class Main {
    private static final Scanner entrada = new Scanner(System.in);
    private static final Frota frota = new Frota();

    public static void main(String[] args) {
        frota.cadastrarGaragem("Congonhas");
        frota.cadastrarGaragem("Guarulhos");

        for (int numero = 1; numero <= 8; numero++) {
            frota.cadastrarVeiculo(numero, 8);
        }

        System.out.println("=== Controle de Fretamento ===");
        System.out.println("Garagens: Congonhas e Guarulhos");
        System.out.println("Frota inicial: vans 1 a 8, com capacidade para 8 passageiros.");

        boolean continuar = true;

        while (continuar) {
            exibirMenu();
            int opcao = lerInteiro("Opção: ");

            try {
                switch (opcao) {
                    case 0 -> continuar = false;
                    case 1 -> cadastrarVeiculo();
                    case 2 -> cadastrarGaragem();
                    case 3 -> frota.iniciarJornada();
                    case 4 -> frota.encerrarJornada();
                    case 5 -> liberarViagem();
                    case 6 -> listarVeiculos();
                    case 7 -> informarQuantidadeViagens();
                    case 8 -> listarViagens();
                    case 9 -> informarPassageiros();
                    default -> System.out.println("Opção inválida.");
                }
            } catch (IllegalArgumentException | IllegalStateException e) {
                System.out.println("Não foi possível concluir: " + e.getMessage());
            }
        }

        System.out.println("Sistema finalizado.");
    }

    private static void exibirMenu() {
        System.out.println("""
                
                0. Finalizar
                1. Cadastrar veículo
                2. Cadastrar garagem
                3. Iniciar jornada
                4. Encerrar jornada
                5. Liberar viagem entre garagens
                6. Listar veículos em uma garagem
                7. Informar quantidade de viagens entre origem e destino
                8. Listar viagens entre origem e destino
                9. Informar passageiros transportados entre origem e destino
                """);
    }

    private static void cadastrarVeiculo() {
        int numero = lerInteiro("Número do veículo: ");
        int capacidade = lerInteiro("Capacidade de passageiros: ");
        frota.cadastrarVeiculo(numero, capacidade);
        System.out.println("Veículo cadastrado.");
    }

    private static void cadastrarGaragem() {
        String nome = lerTexto("Nome da garagem: ");
        frota.cadastrarGaragem(nome);
        System.out.println("Garagem cadastrada.");
    }

    private static void liberarViagem() {
        String origem = lerTexto("Origem: ");
        String destino = lerTexto("Destino: ");
        int passageiros = lerInteiro("Quantidade de passageiros: ");

        Viagem viagem = frota.liberarViagem(origem, destino, passageiros);
        System.out.println("Viagem liberada: veículo " + viagem.numeroVeiculo
                + ", " + viagem.passageiros + " passageiros.");
    }

    private static void listarVeiculos() {
        String garagem = lerTexto("Nome da garagem: ");
        frota.listarVeiculos(garagem);
    }

    private static void informarQuantidadeViagens() {
        String origem = lerTexto("Origem: ");
        String destino = lerTexto("Destino: ");

        System.out.println("Quantidade de viagens: "
                + frota.buscarViagens(origem, destino).size());
    }

    private static void listarViagens() {
        String origem = lerTexto("Origem: ");
        String destino = lerTexto("Destino: ");
        List<Viagem> viagens = frota.buscarViagens(origem, destino);

        if (viagens.isEmpty()) {
            System.out.println("Nenhuma viagem encontrada.");
            return;
        }

        viagens.forEach(System.out::println);
    }

    private static void informarPassageiros() {
        String origem = lerTexto("Origem: ");
        String destino = lerTexto("Destino: ");

        int total = frota.buscarViagens(origem, destino)
                .stream()
                .mapToInt(viagem -> viagem.passageiros)
                .sum();

        System.out.println("Passageiros transportados: " + total);
    }

    private static String lerTexto(String mensagem) {
        System.out.print(mensagem);
        String texto = entrada.nextLine().trim();

        if (texto.isEmpty()) {
            throw new IllegalArgumentException("o campo não pode ficar vazio.");
        }

        return texto;
    }

    private static int lerInteiro(String mensagem) {
        while (true) {
            System.out.print(mensagem);

            try {
                return Integer.parseInt(entrada.nextLine().trim());
            } catch (NumberFormatException e) {
                System.out.println("Digite um número inteiro válido.");
            }
        }
    }

    static class Frota {
        private final Map<String, Garagem> garagens = new LinkedHashMap<>();
        private final Map<Integer, Veiculo> veiculos = new TreeMap<>();
        private final List<Viagem> viagens = new ArrayList<>();
        private boolean jornadaIniciada;

        void cadastrarGaragem(String nome) {
            exigirJornadaEncerrada();

            String chave = normalizar(nome);
            if (garagens.containsKey(chave)) {
                throw new IllegalArgumentException("já existe uma garagem com esse nome.");
            }

            garagens.put(chave, new Garagem(nome.trim()));
        }

        void cadastrarVeiculo(int numero, int capacidade) {
            exigirJornadaEncerrada();

            if (numero <= 0) {
                throw new IllegalArgumentException("o número do veículo deve ser positivo.");
            }

            if (capacidade <= 0) {
                throw new IllegalArgumentException("a capacidade deve ser positiva.");
            }

            if (veiculos.containsKey(numero)) {
                throw new IllegalArgumentException("já existe um veículo com esse número.");
            }

            veiculos.put(numero, new Veiculo(numero, capacidade));
        }

        void iniciarJornada() {
            if (jornadaIniciada) {
                throw new IllegalStateException("a jornada já foi iniciada.");
            }

            if (garagens.size() < 2) {
                throw new IllegalStateException("são necessárias pelo menos duas garagens.");
            }

            for (Garagem garagem : garagens.values()) {
                garagem.veiculos.clear();
            }

            List<Garagem> listaGaragens = new ArrayList<>(garagens.values());
            int indiceGaragem = 0;

            for (Veiculo veiculo : veiculos.values()) {
                Garagem garagem = listaGaragens.get(indiceGaragem % listaGaragens.size());
                garagem.veiculos.push(veiculo);
                veiculo.garagemAtual = garagem.nome;
                indiceGaragem++;
            }

            viagens.clear();
            jornadaIniciada = true;
            System.out.println("Jornada iniciada. Veículos distribuídos entre as garagens.");
        }

        void encerrarJornada() {
            exigirJornadaIniciada();

            System.out.println("Passageiros transportados por veículo:");
            for (Veiculo veiculo : veiculos.values()) {
                int total = viagens.stream()
                        .filter(viagem -> viagem.numeroVeiculo == veiculo.numero)
                        .mapToInt(viagem -> viagem.passageiros)
                        .sum();

                System.out.println("Veículo " + veiculo.numero + ": " + total + " passageiros");
            }

            viagens.clear();
            jornadaIniciada = false;
            System.out.println("Jornada encerrada. Registros de viagens removidos.");
        }

        Viagem liberarViagem(String nomeOrigem, String nomeDestino, int passageiros) {
            exigirJornadaIniciada();

            Garagem origem = buscarGaragem(nomeOrigem);
            Garagem destino = buscarGaragem(nomeDestino);

            if (origem == destino) {
                throw new IllegalArgumentException("origem e destino devem ser diferentes.");
            }

            Veiculo veiculo = origem.veiculos.peek();

            if (veiculo == null) {
                throw new IllegalStateException(
                        "a garagem de origem está vazia; aguarde um veículo retornar.");
            }

            if (passageiros != veiculo.capacidade) {
                throw new IllegalArgumentException(
                        "a viagem exige lotação completa: " + veiculo.capacidade + " passageiros.");
            }

            origem.veiculos.pop();
            destino.veiculos.push(veiculo);
            veiculo.garagemAtual = destino.nome;

            Viagem viagem = new Viagem(
                    veiculo.numero,
                    origem.nome,
                    destino.nome,
                    passageiros
            );

            viagens.add(viagem);
            return viagem;
        }

        void listarVeiculos(String nomeGaragem) {
            exigirJornadaIniciada();

            Garagem garagem = buscarGaragem(nomeGaragem);
            System.out.println("Garagem " + garagem.nome
                    + " — veículos: " + garagem.veiculos.size());

            if (garagem.veiculos.isEmpty()) {
                System.out.println("Potencial de transporte: 0 passageiros.");
                return;
            }

            int potencial = 0;
            int posicao = 1;

            for (Veiculo veiculo : garagem.veiculos) {
                potencial += veiculo.capacidade;
                String proximo = posicao == 1 ? " — próximo a sair" : "";

                System.out.println(posicao + ". Veículo " + veiculo.numero
                        + " (capacidade " + veiculo.capacidade + ")" + proximo);
                posicao++;
            }

            System.out.println("Potencial de transporte: " + potencial + " passageiros.");
        }

        List<Viagem> buscarViagens(String origem, String destino) {
            exigirJornadaIniciada();
            buscarGaragem(origem);
            buscarGaragem(destino);

            return viagens.stream()
                    .filter(viagem -> viagem.origem.equalsIgnoreCase(origem.trim())
                            && viagem.destino.equalsIgnoreCase(destino.trim()))
                    .toList();
        }

        private Garagem buscarGaragem(String nome) {
            Garagem garagem = garagens.get(normalizar(nome));

            if (garagem == null) {
                throw new IllegalArgumentException("garagem não encontrada: " + nome);
            }

            return garagem;
        }

        private void exigirJornadaIniciada() {
            if (!jornadaIniciada) {
                throw new IllegalStateException("inicie a jornada antes desta operação.");
            }
        }

        private void exigirJornadaEncerrada() {
            if (jornadaIniciada) {
                throw new IllegalStateException(
                        "cadastros só podem ser realizados com a jornada encerrada.");
            }
        }

        private String normalizar(String texto) {
            return texto.trim().toLowerCase(Locale.ROOT);
        }
    }

    static class Garagem {
        private final String nome;
        private final Deque<Veiculo> veiculos = new ArrayDeque<>();

        Garagem(String nome) {
            this.nome = nome;
        }
    }

    static class Veiculo {
        private final int numero;
        private final int capacidade;
        private String garagemAtual;

        Veiculo(int numero, int capacidade) {
            this.numero = numero;
            this.capacidade = capacidade;
        }
    }

    static class Viagem {
        private final int numeroVeiculo;
        private final String origem;
        private final String destino;
        private final int passageiros;
        private final Date data;

        Viagem(int numeroVeiculo, String origem, String destino, int passageiros) {
            this.numeroVeiculo = numeroVeiculo;
            this.origem = origem;
            this.destino = destino;
            this.passageiros = passageiros;
            this.data = new Date();
        }

        @Override
        public String toString() {
            return "Veículo " + numeroVeiculo + " | " + origem + " → " + destino
                    + " | " + passageiros + " passageiros | " + data;
        }
    }
                           }
