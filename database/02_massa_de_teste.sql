-- =============================================================
-- Papelaria - Massa de teste para demonstração
-- Executar depois de 01_setup_database.sql
--
-- ATENÇÃO: este script APAGA todos os dados das tabelas antes de
-- inserir os dados de teste. Pode ser executado várias vezes.
--
-- Usuários de teste (login / senha):
--   admin        / admin123  (ADMIN)
--   ana.souza    / 123456    (SALESPERSON)
--   bruno.lima   / 123456    (SALESPERSON)
--   carla.mendes / 123456    (STOCK_CLERK)
-- As senhas são gravadas como hash SHA-256 em hexadecimal minúsculo.
--
-- Todos os nomes, CPFs, CNPJs, e-mails e telefones são fictícios.
-- =============================================================

USE papers_please;

-- -------------------------------------------------------------
-- Limpeza (filhas primeiro; FK desligada só durante a limpeza)
-- -------------------------------------------------------------
SET FOREIGN_KEY_CHECKS = 0;
TRUNCATE TABLE inventory_movements;
TRUNCATE TABLE special_offer_products;
TRUNCATE TABLE special_offers;
TRUNCATE TABLE purchase_order_items;
TRUNCATE TABLE purchase_orders;
TRUNCATE TABLE sale_items;
TRUNCATE TABLE sales;
TRUNCATE TABLE inventory;
TRUNCATE TABLE supplier_products;
TRUNCATE TABLE suppliers;
TRUNCATE TABLE products;
TRUNCATE TABLE categories;
TRUNCATE TABLE customers;
TRUNCATE TABLE users;
SET FOREIGN_KEY_CHECKS = 1;

-- -------------------------------------------------------------
-- Usuários
-- -------------------------------------------------------------
INSERT INTO users (user_id, full_name, username, password_hash, email, role, is_active, created_at, last_login_at) VALUES
(1, 'Administrador do Sistema', 'admin',        SHA2('admin123', 256), 'admin@papelaria.exemplo',  'ADMIN',       TRUE, '2026-08-01 08:00:00', '2026-11-26 08:30:00'),
(2, 'Ana Souza',                'ana.souza',    SHA2('123456', 256),   'ana@papelaria.exemplo',    'SALESPERSON', TRUE, '2026-08-01 08:10:00', NULL),
(3, 'Bruno Lima',               'bruno.lima',   SHA2('123456', 256),   'bruno@papelaria.exemplo',  'SALESPERSON', TRUE, '2026-08-01 08:15:00', NULL),
(4, 'Carla Mendes',             'carla.mendes', SHA2('123456', 256),   'carla@papelaria.exemplo',  'STOCK_CLERK', TRUE, '2026-08-01 08:20:00', NULL);

-- -------------------------------------------------------------
-- Clientes
-- -------------------------------------------------------------
INSERT INTO customers (customer_id, full_name, cpf, phone, email, address, city, uf, cep, is_active, created_at) VALUES
(1,  'Mariana Costa',      '10120230341', '(11) 91234-0001', 'mariana.costa@email.exemplo',   'Rua das Flores, 120',        'São Paulo',     'SP', '01310000', TRUE,  '2026-08-02 10:00:00'),
(2,  'Rafael Oliveira',    '20230340452', '(11) 91234-0002', 'rafael.oliveira@email.exemplo', 'Av. Paulista, 1500',         'São Paulo',     'SP', '01311000', TRUE,  '2026-08-03 11:20:00'),
(3,  'Juliana Pereira',    '30340450563', '(11) 91234-0003', 'juliana.pereira@email.exemplo', 'Rua Vergueiro, 800',         'São Paulo',     'SP', '01504000', TRUE,  '2026-08-05 09:45:00'),
(4,  'Lucas Fernandes',    '40450560674', '(11) 91234-0004', 'lucas.fernandes@email.exemplo', 'Rua Augusta, 455',           'São Paulo',     'SP', '01305000', TRUE,  '2026-08-10 15:30:00'),
(5,  'Patrícia Almeida',   '50560670785', '(11) 91234-0005', 'patricia.almeida@email.exemplo','Rua Domingos de Morais, 90', 'São Paulo',     'SP', '04010000', TRUE,  '2026-08-20 14:10:00'),
(6,  'Gustavo Ribeiro',    '60670780896', '(11) 91234-0006', 'gustavo.ribeiro@email.exemplo', 'Av. Brasil, 300',            'Guarulhos',     'SP', '07010000', FALSE, '2026-09-01 10:05:00'),
(7,  'Fernanda Martins',   '70780890907', '(11) 91234-0007', 'fernanda.martins@email.exemplo','Rua XV de Novembro, 50',     'Santo André',   'SP', '09010000', TRUE,  '2026-09-12 16:40:00'),
(8,  'Escola Aprender Ltda', NULL,        '(11) 3456-0008',  'compras@aprender.exemplo',      'Rua da Escola, 10',          'São Bernardo do Campo', 'SP', '09710000', TRUE, '2026-10-01 09:00:00'),
(9,  'Thiago Rocha',       '90900100129', '(11) 91234-0009', 'thiago.rocha@email.exemplo',    'Rua Tamandaré, 210',         'São Paulo',     'SP', '01525000', TRUE,  '2026-10-15 13:25:00'),
(10, 'Camila Barbosa',     '01011121230', '(11) 91234-0010', NULL,                            NULL,                         NULL,            NULL, NULL,      TRUE , '2026-11-01 17:50:00');

-- -------------------------------------------------------------
-- Categorias
-- -------------------------------------------------------------
INSERT INTO categories (category_id, name, description) VALUES
(1, 'Material Escolar', 'Cadernos, lápis, canetas, mochilas e afins'),
(2, 'Escritório',       'Grampeadores, clips, pastas, calculadoras'),
(3, 'Informática',      'Periféricos e acessórios de informática'),
(4, 'Livros',           'Livros, dicionários e livros infantis'),
(5, 'Papéis',           'Papel sulfite, cartolinas e papéis especiais'),
(6, 'Impressão',        'Impressoras, cartuchos e suprimentos');

-- -------------------------------------------------------------
-- Produtos
-- -------------------------------------------------------------
INSERT INTO products (product_id, category_id, bar_code, name, description, brand, cost_price, sale_price, unit) VALUES
(1,  1, '7890000000011', 'Caderno Universitário 10 Matérias', '200 folhas, capa dura',          'Tilibra',          18.50,  32.90, 'UN'),
(2,  1, '7890000000028', 'Caderno Brochura',                  '96 folhas, pautado',             'Tilibra',           4.20,   8.90, 'UN'),
(3,  1, '7890000000035', 'Lápis Preto HB nº 2',               NULL,                             'Faber-Castell',     0.80,   1.90, 'UN'),
(4,  1, '7890000000042', 'Caneta Esferográfica Azul',         'Ponta média 1.0mm',              'BIC',               0.90,   2.50, 'UN'),
(5,  1, '7890000000059', 'Caneta Esferográfica Preta',        'Ponta média 1.0mm',              'BIC',               0.90,   2.50, 'UN'),
(6,  1, '7890000000066', 'Borracha Branca',                   NULL,                             'Faber-Castell',     0.70,   1.80, 'UN'),
(7,  1, '7890000000073', 'Lápis de Cor 24 Cores',             NULL,                             'Faber-Castell',    14.00,  26.90, 'CX'),
(8,  1, '7890000000080', 'Mochila Escolar',                   'Com rodinhas',                   'Sestini',          65.00, 129.90, 'UN'),
(9,  1, '7890000000097', 'Cola Branca 90g',                   NULL,                             'Tenaz',             2.10,   4.90, 'UN'),
(10, 1, '7890000000103', 'Tesoura Escolar sem Ponta',         NULL,                             'Tramontina',        3.50,   7.90, 'UN'),
(11, 2, '7890000000110', 'Grampeador 26/6',                   'Capacidade 20 folhas',           'Jocar',            12.00,  24.90, 'UN'),
(12, 2, '7890000000127', 'Grampos 26/6',                      'Caixa com 5000 unidades',        'Jocar',             4.00,   8.90, 'CX'),
(13, 2, '7890000000134', 'Clips nº 2/0',                      'Caixa com 100 unidades',         'ACC',               2.50,   5.50, 'CX'),
(14, 2, '7890000000141', 'Pasta Suspensa Kraft',              NULL,                             'Dello',             1.80,   3.90, 'UN'),
(15, 2, '7890000000158', 'Bloco Adesivo 76x76mm',             'Bloco com 100 folhas',           '3M',                6.50,  13.90, 'PCT'),
(16, 2, '7890000000165', 'Calculadora de Mesa 12 Dígitos',    NULL,                             'Casio',            28.00,  54.90, 'UN'),
(17, 3, '7890000000172', 'Pen Drive 32GB',                    'USB 3.0',                        'SanDisk',          22.00,  44.90, 'UN'),
(18, 3, '7890000000189', 'Mouse Óptico USB',                  NULL,                             'Logitech',         25.00,  49.90, 'UN'),
(19, 3, '7890000000196', 'Teclado USB ABNT2',                 NULL,                             'Logitech',         45.00,  89.90, 'UN'),
(20, 4, '7890000000202', 'Dicionário da Língua Portuguesa',   'Edição escolar',                 'Melhoramentos',    18.00,  34.90, 'UN'),
(21, 4, '7890000000219', 'Livro de Colorir Infantil',         NULL,                             'Ciranda Cultural',  7.00,  15.90, 'UN'),
(22, 5, '7890000000226', 'Papel Sulfite A4',                  'Pacote com 500 folhas, 75g/m²',  'Chamex',           19.00,  32.90, 'RESMA'),
(23, 5, '7890000000233', 'Cartolina Branca',                  '50x66cm',                        'Off Paper',         0.60,   1.50, 'UN'),
(24, 6, '7890000000240', 'Impressora Multifuncional Jato de Tinta', 'Imprime, copia e digitaliza', 'HP',          380.00, 649.90, 'UN'),
(25, 6, '7890000000257', 'Cartucho de Tinta Preto 667',       NULL,                             'HP',               42.00,  79.90, 'UN'),
(26, 6, '7890000000264', 'Cartucho de Tinta Colorido 667',    NULL,                             'HP',               48.00,  89.90, 'UN');

-- -------------------------------------------------------------
-- Fornecedores
-- -------------------------------------------------------------
INSERT INTO suppliers (supplier_id, legal_name, trade_name, cnpj, phone, email, address, contact_name, created_at) VALUES
(1, 'Distribuidora Escolar Paulista Ltda',      'DistriEscolar',  '11222333000101', '(11) 3000-1001', 'vendas@distriescolar.exemplo', 'Rua do Comércio, 100 - São Paulo/SP',   'Roberto Nunes',   '2026-08-01 09:00:00'),
(2, 'Escritório Total Comércio de Materiais Ltda','Escritório Total','22333444000102', '(11) 3000-1002', 'contato@escritoriototal.exemplo','Av. das Nações, 2000 - São Paulo/SP', 'Sandra Lopes',    '2026-08-01 09:10:00'),
(3, 'InfoTech Distribuidora de Informática Ltda','InfoTech',       '33444555000103', '(11) 3000-1003', 'comercial@infotech.exemplo',   'Rua Santa Ifigênia, 300 - São Paulo/SP','Marcos Teixeira', '2026-08-01 09:20:00'),
(4, 'Saber Distribuidora de Livros Ltda',       'Saber Livros',   '44555666000104', '(11) 3000-1004', 'pedidos@saberlivros.exemplo',  'Rua dos Livreiros, 45 - São Paulo/SP',  'Helena Prado',    '2026-08-01 09:30:00'),
(5, 'PrintCenter Suprimentos de Impressão Ltda','PrintCenter',    '55666777000105', '(11) 3000-1005', 'vendas@printcenter.exemplo',   'Av. Industrial, 900 - Osasco/SP',       'Diego Matos',     '2026-08-01 09:40:00');

-- -------------------------------------------------------------
-- N:N Fornecedor <-> Produto
-- -------------------------------------------------------------
INSERT INTO supplier_products (supplier_id, product_id, supplier_code, cost_price, delivery_days) VALUES
(1, 1,  'DE-CAD10M',  18.50, 3),
(1, 2,  'DE-CADBRO',   4.20, 3),
(1, 3,  'DE-LAPHB',    0.80, 3),
(1, 4,  'DE-CANAZ',    0.90, 3),
(1, 5,  'DE-CANPR',    0.90, 3),
(1, 6,  'DE-BORR',     0.70, 3),
(1, 7,  'DE-LAPCOR24',14.00, 3),
(1, 8,  'DE-MOCH',    65.00, 5),
(1, 9,  'DE-COLA90',   2.10, 3),
(1, 10, 'DE-TESOU',    3.50, 3),
(1, 21, 'DE-LIVCOL',   7.20, 5),
(1, 23, 'DE-CARTOL',   0.60, 3),
(2, 4,  'ET-0042',     0.95, 2),
(2, 5,  'ET-0043',     0.95, 2),
(2, 11, 'ET-0110',    12.00, 2),
(2, 12, 'ET-0111',     4.00, 2),
(2, 13, 'ET-0130',     2.50, 2),
(2, 14, 'ET-0140',     1.80, 2),
(2, 15, 'ET-0150',     6.50, 2),
(2, 16, 'ET-0160',    28.00, 4),
(2, 22, 'ET-0220',    19.50, 2),
(3, 17, 'IT-PD32',    22.00, 4),
(3, 18, 'IT-MOUSE',   25.00, 4),
(3, 19, 'IT-TECL',    45.00, 4),
(3, 24, 'IT-IMPMF',  385.00, 7),
(4, 20, 'SL-DIC01',   18.00, 6),
(4, 21, 'SL-COL01',    7.00, 6),
(5, 22, 'PC-SULA4',   19.00, 3),
(5, 24, 'PC-HPMF',   380.00, 5),
(5, 25, 'PC-667PR',   42.00, 3),
(5, 26, 'PC-667CL',   48.00, 3);

-- -------------------------------------------------------------
-- Estoque
-- -------------------------------------------------------------
INSERT INTO inventory (product_id, quantity, min_stock, location) VALUES
(1,  0, 10, 'Corredor 1 - A1'),
(2,  0, 10, 'Corredor 1 - A2'),
(3,  0, 50, 'Corredor 1 - B1'),
(4,  0, 50, 'Corredor 1 - B2'),
(5,  0, 50, 'Corredor 1 - B2'),
(6,  0, 20, 'Corredor 1 - B3'),
(7,  0,  5, 'Corredor 1 - C1'),
(8,  0,  3, 'Corredor 1 - D1'),
(9,  0, 10, 'Corredor 1 - C2'),
(10, 0,  5, 'Corredor 1 - C3'),
(11, 0,  3, 'Corredor 2 - A1'),
(12, 0,  5, 'Corredor 2 - A2'),
(13, 0, 10, 'Corredor 2 - A3'),
(14, 0, 20, 'Corredor 2 - B1'),
(15, 0, 10, 'Corredor 2 - B2'),
(16, 0,  2, 'Corredor 2 - C1'),
(17, 0,  5, 'Balcão - Vitrine 1'),
(18, 0,  5, 'Balcão - Vitrine 1'),
(19, 0,  3, 'Balcão - Vitrine 2'),
(20, 0,  2, 'Corredor 3 - A1'),
(21, 0,  5, 'Corredor 3 - A2'),
(22, 0, 15, 'Depósito - P1'),
(23, 0, 30, 'Corredor 3 - B1'),
(24, 0,  2, 'Balcão - Vitrine 2'),
(25, 0, 10, 'Balcão - Vitrine 3'),
(26, 0,  5, 'Balcão - Vitrine 3');

-- -------------------------------------------------------------
-- Pedidos de compra
-- -------------------------------------------------------------
INSERT INTO purchase_orders (purchase_order_id, supplier_id, user_id, order_date, receive_date, status, observation) VALUES
(1, 1, 4, '2026-08-05 10:00:00', '2026-08-08 14:00:00', 'RECEIVED', 'Reposição para volta às aulas do 2º semestre'),
(2, 5, 4, '2026-09-10 09:30:00', '2026-09-14 11:00:00', 'RECEIVED', NULL),
(3, 3, 1, '2026-10-02 15:00:00', '2026-10-06 10:30:00', 'RECEIVED', NULL),
(4, 5, 4, '2026-11-24 16:00:00', NULL,                  'OPEN',     'Reposição de impressoras e cartuchos');

INSERT INTO purchase_order_items (purchase_order_id, product_id, quantity, unit_cost, subtotal) VALUES
(1, 1,   40, 18.50, 0),
(1, 3,  200,  0.80, 0),
(1, 4,  300,  0.90, 0),
(1, 7,   30, 14.00, 0),
(2, 22,  50, 19.00, 0),
(2, 25,  12, 42.00, 0),
(2, 26,  15, 48.00, 0),
(3, 17,   5, 22.00, 0),
(3, 18,  15, 25.00, 0),
(4, 24,   3,380.00, 0),
(4, 25,  20, 42.00, 0);

UPDATE purchase_order_items SET subtotal = quantity * unit_cost;

UPDATE purchase_orders po
SET total_value = (SELECT SUM(poi.subtotal) FROM purchase_order_items poi
                   WHERE poi.purchase_order_id = po.purchase_order_id);

-- -------------------------------------------------------------
-- Vendas
-- -------------------------------------------------------------
INSERT INTO sales (sale_id, customer_id, user_id, sale_date, subtotal, discount, total_value, payment_method, status) VALUES
(1,  1,    2, '2026-08-10 10:15:00', 0,  0.00, 0, 'PIX',    'COMPLETED'),
(2,  NULL, 3, '2026-08-15 14:30:00', 0,  0.00, 0, 'CASH',   'COMPLETED'),
(3,  3,    2, '2026-08-28 09:40:00', 0, 10.00, 0, 'CREDIT', 'COMPLETED'),
(4,  5,    3, '2026-09-05 16:20:00', 0,  0.00, 0, 'DEBIT',  'COMPLETED'),
(5,  2,    2, '2026-09-18 11:05:00', 0,  0.00, 0, 'PIX',    'COMPLETED'),
(6,  NULL, 3, '2026-09-30 15:45:00', 0,  0.00, 0, 'CASH',   'COMPLETED'),
(7,  7,    2, '2026-10-08 10:30:00', 0,  0.00, 0, 'CREDIT', 'COMPLETED'),
(8,  4,    3, '2026-10-20 13:10:00', 0,  5.00, 0, 'PIX',    'COMPLETED'),
(9,  6,    2, '2026-10-25 17:00:00', 0,  0.00, 0, 'DEBIT',  'CANCELED'),
(10, 8,    2, '2026-11-03 09:20:00', 0,  0.00, 0, 'CREDIT', 'COMPLETED'),
(11, NULL, 3, '2026-11-12 14:00:00', 0,  0.00, 0, 'CASH',   'COMPLETED'),
(12, 9,    2, '2026-11-21 10:45:00', 0,  0.00, 0, 'PIX',    'COMPLETED'),
(13, 1,    3, '2026-11-25 11:30:00', 0,  0.00, 0, 'DEBIT',  'COMPLETED'),
(14, 10,   2, '2026-11-26 09:15:00', 0,  0.00, 0, 'PIX',    'COMPLETED');

-- discount do item = desconto total da linha (ex.: promoção Black Friday na venda 12)
INSERT INTO sale_items (sale_id, product_id, quantity, unit_price, discount, subtotal) VALUES
(1,  1,  2,  32.90,  0.00, 0),
(1,  4,  5,   2.50,  0.00, 0),
(1,  6,  2,   1.80,  0.00, 0),
(2,  3, 10,   1.90,  0.00, 0),
(2,  9,  2,   4.90,  0.00, 0),
(3,  8,  1, 129.90,  0.00, 0),
(3,  7,  1,  26.90,  0.00, 0),
(3,  2,  3,   8.90,  0.00, 0),
(4, 22,  2,  32.90,  0.00, 0),
(4, 25,  1,  79.90,  0.00, 0),
(5, 24,  1, 649.90,  0.00, 0),
(5, 26,  1,  89.90,  0.00, 0),
(6, 15,  2,  13.90,  0.00, 0),
(6, 13,  1,   5.50,  0.00, 0),
(6,  4,  4,   2.50,  0.00, 0),
(7, 17,  3,  44.90,  0.00, 0),
(7, 18,  1,  49.90,  0.00, 0),
(8, 20,  1,  34.90,  0.00, 0),
(8, 21,  2,  15.90,  0.00, 0),
(9, 19,  1,  89.90,  0.00, 0),
(10, 16, 1,  54.90,  0.00, 0),
(10, 11, 1,  24.90,  0.00, 0),
(10, 12, 2,   8.90,  0.00, 0),
(11, 23, 10,  1.50,  0.00, 0),
(11,  9, 1,   4.90,  0.00, 0),
(11, 10, 2,   7.90,  0.00, 0),
(12, 25, 2,  79.90, 15.98, 0),
(12, 17, 1,  44.90,  4.49, 0),
(13,  1, 1,  32.90,  0.00, 0),
(13,  5, 3,   2.50,  0.00, 0),
(13, 14, 5,   3.90,  0.00, 0),
(14, 24, 1, 649.90, 32.50, 0),
(14, 25, 1,  79.90,  7.99, 0);

UPDATE sale_items SET subtotal = quantity * unit_price - discount;

UPDATE sales s
SET subtotal    = (SELECT SUM(si.subtotal) FROM sale_items si WHERE si.sale_id = s.sale_id),
    total_value = (SELECT SUM(si.subtotal) FROM sale_items si WHERE si.sale_id = s.sale_id) - s.discount;

-- -------------------------------------------------------------
-- Promoções
-- -------------------------------------------------------------
INSERT INTO special_offers (special_offer_id, name, description, start_date, end_date, is_active) VALUES
(1, 'Black Friday 2026',      'Descontos em informática e impressão', '2026-11-20', '2026-11-30', TRUE),
(2, 'Volta às Aulas 2027',    'Material escolar com desconto',        '2027-01-15', '2027-02-28', TRUE),
(3, 'Semana do Estudante 2026','Promoção encerrada',                  '2026-08-05', '2026-08-11', FALSE);

INSERT INTO special_offer_products (special_offer_id, product_id, discount_percent) VALUES
(1, 17, 10.00),
(1, 18, 15.00),
(1, 24,  5.00),
(1, 25, 10.00),
(2, 1,  15.00),
(2, 2,  10.00),
(2, 7,  15.00),
(2, 8,  20.00),
(3, 1,  10.00),
(3, 3,  20.00);

-- -------------------------------------------------------------
-- Movimentações de estoque
-- -------------------------------------------------------------

-- 1) Estoque inicial (ajuste feito na implantação do sistema)
INSERT INTO inventory_movements (product_id, user_id, type, quantity, reason, observation, movement_date) VALUES
(1,  4, 'ENTRY',  10, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(2,  4, 'ENTRY',  50, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(3,  4, 'ENTRY', 100, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(4,  4, 'ENTRY', 150, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(5,  4, 'ENTRY', 150, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(6,  4, 'ENTRY',  80, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(7,  4, 'ENTRY',   5, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(8,  4, 'ENTRY',   3, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(9,  4, 'ENTRY',  40, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(10, 4, 'ENTRY',  25, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(11, 4, 'ENTRY',  10, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(12, 4, 'ENTRY',  20, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(13, 4, 'ENTRY',  30, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(14, 4, 'ENTRY',  60, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(15, 4, 'ENTRY',  25, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(16, 4, 'ENTRY',   5, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(17, 4, 'ENTRY',   2, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(18, 4, 'ENTRY',   5, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(19, 4, 'ENTRY',   8, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(20, 4, 'ENTRY',   6, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(21, 4, 'ENTRY',  15, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(22, 4, 'ENTRY',  10, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(23, 4, 'ENTRY', 100, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(24, 4, 'ENTRY',   3, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00'),
(25, 4, 'ENTRY',   2, 'ADJUSTMENT', 'Estoque inicial', '2026-08-01 09:00:00');

-- 2) Entradas dos pedidos de compra recebidos
INSERT INTO inventory_movements (product_id, user_id, type, quantity, reason, purchase_order_id, observation, movement_date)
SELECT poi.product_id, po.user_id, 'ENTRY', poi.quantity, 'PURCHASE', po.purchase_order_id,
       CONCAT('Recebimento do pedido #', po.purchase_order_id), po.receive_date
FROM purchase_order_items poi
JOIN purchase_orders po ON po.purchase_order_id = poi.purchase_order_id
WHERE po.status = 'RECEIVED';

-- 3) Saídas das vendas concluídas (vendas canceladas não baixam estoque)
INSERT INTO inventory_movements (product_id, user_id, type, quantity, reason, sale_id, observation, movement_date)
SELECT si.product_id, s.user_id, 'EXIT', si.quantity, 'SALE', s.sale_id,
       CONCAT('Venda #', s.sale_id), s.sale_date
FROM sale_items si
JOIN sales s ON s.sale_id = si.sale_id
WHERE s.status = 'COMPLETED';

-- 4) Perda
INSERT INTO inventory_movements (product_id, user_id, type, quantity, reason, observation, movement_date) VALUES
(23, 4, 'EXIT', 2, 'LOSS', 'Cartolinas danificadas por umidade', '2026-10-15 08:30:00');

-- -------------------------------------------------------------
-- Saldo do estoque = soma das entradas - soma das saídas
-- Resultado: produtos 8, 17, 24 e 25 ficam com estoque baixo
-- (quantity <= min_stock), para demonstrar essa consulta
-- -------------------------------------------------------------
UPDATE inventory i
SET quantity = (
    SELECT COALESCE(SUM(CASE m.type WHEN 'ENTRY' THEN m.quantity ELSE -m.quantity END), 0)
    FROM inventory_movements m
    WHERE m.product_id = i.product_id
);
