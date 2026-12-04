-- -------------------------------------------------------------
-- Criação do banco de dados e das tabelas para o sistema "Papers, Please"
-- -------------------------------------------------------------
CREATE DATABASE IF NOT EXISTS papers_please;

use papers_please;
-- -------------------------------------------------------------
-- Usuários do sistema
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS users (
    user_id         INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    full_name       VARCHAR(100) NOT NULL,
    username        VARCHAR(50)  NOT NULL UNIQUE,
    password_hash   VARCHAR(255) NOT NULL,
    email           VARCHAR(100) UNIQUE,
    role            ENUM('ADMIN', 'SALESPERSON', 'STOCK_CLERK') NOT NULL DEFAULT 'SALESPERSON',
    is_active       BOOLEAN  NOT NULL DEFAULT TRUE,
    created_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    last_login_at   DATETIME NULL
);

-- -------------------------------------------------------------
-- Clientes
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS customers (
    customer_id     INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    full_name       VARCHAR(100) NOT NULL,
    cpf             CHAR(11) UNIQUE,
    phone           VARCHAR(20),
    email           VARCHAR(255) UNIQUE,
    address         VARCHAR(150),
    city            VARCHAR(60),
    uf              CHAR(2),
    cep             CHAR(8),
    is_active       BOOLEAN  NOT NULL DEFAULT TRUE,
    created_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- -------------------------------------------------------------
-- Categorias dos produtos
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS categories (
    category_id     INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    name            VARCHAR(60) NOT NULL UNIQUE,
    description     VARCHAR(200),
    is_active       BOOLEAN NOT NULL DEFAULT TRUE
);

-- -------------------------------------------------------------
-- Produtos (N:1 com categorias)
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS products (
    product_id      INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    category_id     INT UNSIGNED NOT NULL,
    bar_code        VARCHAR(20) UNIQUE,
    name            VARCHAR(100) NOT NULL,
    description     VARCHAR(255),
    brand           VARCHAR(60),
    cost_price      DECIMAL(10,2) NOT NULL CHECK (cost_price >= 0),
    sale_price      DECIMAL(10,2) NOT NULL CHECK (sale_price >= 0),
    unit            VARCHAR(20) NOT NULL DEFAULT 'UN', -- UN, CX, PCT, RESMA
    is_active       BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_products_category
        FOREIGN KEY (category_id) REFERENCES categories(category_id)
);

-- -------------------------------------------------------------
-- Fornecedores
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS suppliers (
    supplier_id     INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    legal_name      VARCHAR(120) NOT NULL,  -- Razão Social
    trade_name      VARCHAR(100),           -- Nome Fantasia
    cnpj            CHAR(14) NOT NULL UNIQUE,
    phone           VARCHAR(20),
    email           VARCHAR(100),
    address         VARCHAR(150),
    contact_name    VARCHAR(100),           -- Nome do vendedor/representante
    is_active       BOOLEAN  NOT NULL DEFAULT TRUE,
    created_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- -------------------------------------------------------------
-- N:N Fornecedor <-> Produto
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS supplier_products (
    supplier_id         INT UNSIGNED NOT NULL,
    product_id          INT UNSIGNED NOT NULL,
    supplier_code       VARCHAR(30),            -- código do produto no catálogo do fornecedor
    cost_price          DECIMAL(10,2) CHECK (cost_price >= 0),
    delivery_days       INT UNSIGNED,           -- prazo de entrega em dias
    PRIMARY KEY (supplier_id, product_id),
    CONSTRAINT fk_supplier_products_supplier
        FOREIGN KEY (supplier_id) REFERENCES suppliers(supplier_id) ON DELETE CASCADE,
    CONSTRAINT fk_supplier_products_product
        FOREIGN KEY (product_id) REFERENCES products(product_id) ON DELETE CASCADE
);

-- -------------------------------------------------------------
-- Estoque (1:1 com produtos)
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS inventory (
    product_id      INT UNSIGNED PRIMARY KEY,
    quantity        INT NOT NULL DEFAULT 0 CHECK (quantity >= 0),
    min_stock       INT NOT NULL DEFAULT 5 CHECK (min_stock >= 0),
    location        VARCHAR(30),            -- ex.: "Prateleira A3"
    updated_at      DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_inventory_product
        FOREIGN KEY (product_id) REFERENCES products(product_id) ON DELETE CASCADE
);

-- -------------------------------------------------------------
-- Vendas
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS sales (
    sale_id         INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    customer_id     INT UNSIGNED NULL,
    user_id         INT UNSIGNED NOT NULL,
    sale_date       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    subtotal        DECIMAL(10,2) NOT NULL CHECK (subtotal >= 0),
    discount        DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (discount >= 0),
    total_value     DECIMAL(10,2) NOT NULL CHECK (total_value >= 0),
    payment_method  ENUM('CASH', 'PIX', 'DEBIT', 'CREDIT') NOT NULL,
    status          ENUM('COMPLETED', 'CANCELED') NOT NULL DEFAULT 'COMPLETED',
    CONSTRAINT fk_sales_customer
        FOREIGN KEY (customer_id) REFERENCES customers(customer_id),
    CONSTRAINT fk_sales_user
        FOREIGN KEY (user_id) REFERENCES users(user_id)
);

-- -------------------------------------------------------------
-- N:N Venda <-> Produto
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS sale_items (
    sale_id         INT UNSIGNED NOT NULL,
    product_id      INT UNSIGNED NOT NULL,
    quantity        INT NOT NULL CHECK (quantity > 0),
    unit_price      DECIMAL(10,2) NOT NULL CHECK (unit_price >= 0),
    discount        DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (discount >= 0),
    subtotal        DECIMAL(10,2) NOT NULL CHECK (subtotal >= 0),
    PRIMARY KEY (sale_id, product_id),
    CONSTRAINT fk_sale_items_sale
        FOREIGN KEY (sale_id) REFERENCES sales(sale_id) ON DELETE CASCADE,
    CONSTRAINT fk_sale_items_product
        FOREIGN KEY (product_id) REFERENCES products(product_id)
);

-- -------------------------------------------------------------
-- Pedidos de compra (para fornecedores)
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS purchase_orders (
    purchase_order_id   INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    supplier_id         INT UNSIGNED NOT NULL,
    user_id             INT UNSIGNED NOT NULL,
    order_date          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    receive_date        DATETIME NULL,
    total_value         DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (total_value >= 0),
    status              ENUM('OPEN', 'RECEIVED', 'CANCELED') NOT NULL DEFAULT 'OPEN',
    observation         VARCHAR(200),
    CONSTRAINT fk_purchase_orders_supplier
        FOREIGN KEY (supplier_id) REFERENCES suppliers(supplier_id),
    CONSTRAINT fk_purchase_orders_user
        FOREIGN KEY (user_id) REFERENCES users(user_id)
);

-- -------------------------------------------------------------
-- N:N Pedido de Compra <-> Produto
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS purchase_order_items (
    purchase_order_id   INT UNSIGNED NOT NULL,
    product_id          INT UNSIGNED NOT NULL,
    quantity            INT NOT NULL CHECK (quantity > 0),
    unit_cost           DECIMAL(10,2) NOT NULL CHECK (unit_cost >= 0),
    subtotal            DECIMAL(10,2) NOT NULL CHECK (subtotal >= 0),
    PRIMARY KEY (purchase_order_id, product_id),
    CONSTRAINT fk_purchase_order_items_order
        FOREIGN KEY (purchase_order_id) REFERENCES purchase_orders(purchase_order_id) ON DELETE CASCADE,
    CONSTRAINT fk_purchase_order_items_product
        FOREIGN KEY (product_id) REFERENCES products(product_id)
);

-- -------------------------------------------------------------
-- Promoções
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS special_offers (
    special_offer_id    INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    name                VARCHAR(100) NOT NULL,
    description         VARCHAR(255),
    start_date          DATE NOT NULL,
    end_date            DATE NOT NULL,
    is_active           BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT chk_special_offers_dates CHECK (end_date >= start_date)
);

-- -------------------------------------------------------------
-- N:N Promoção <-> Produto
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS special_offer_products (
    special_offer_id    INT UNSIGNED NOT NULL,
    product_id          INT UNSIGNED NOT NULL,
    discount_percent    DECIMAL(5,2) NOT NULL CHECK (discount_percent > 0 AND discount_percent <= 100),
    PRIMARY KEY (special_offer_id, product_id),
    CONSTRAINT fk_special_offer_products_offer
        FOREIGN KEY (special_offer_id) REFERENCES special_offers(special_offer_id) ON DELETE CASCADE,
    CONSTRAINT fk_special_offer_products_product
        FOREIGN KEY (product_id) REFERENCES products(product_id) ON DELETE CASCADE
);

-- -------------------------------------------------------------
-- Movimentações de estoque (entradas e saídas)
-- -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS inventory_movements (
    movement_id         INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    product_id          INT UNSIGNED NOT NULL,
    user_id             INT UNSIGNED NOT NULL,
    type                ENUM('ENTRY', 'EXIT') NOT NULL,
    quantity            INT NOT NULL CHECK (quantity > 0),
    reason              ENUM('SALE', 'PURCHASE', 'ADJUSTMENT', 'LOSS', 'RETURN') NOT NULL,
    sale_id             INT UNSIGNED NULL,
    purchase_order_id   INT UNSIGNED NULL,
    observation         VARCHAR(200),
    movement_date       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_inventory_movements_product
        FOREIGN KEY (product_id) REFERENCES products(product_id),
    CONSTRAINT fk_inventory_movements_user
        FOREIGN KEY (user_id) REFERENCES users(user_id),
    CONSTRAINT fk_inventory_movements_sale
        FOREIGN KEY (sale_id) REFERENCES sales(sale_id),
    CONSTRAINT fk_inventory_movements_purchase_order
        FOREIGN KEY (purchase_order_id) REFERENCES purchase_orders(purchase_order_id)
);

-- Criação de usuário para uso do projeto.
-- Nunca libere a senha root para o projeto, crie um usuário específico para o mesmo, como no caso abaixo
CREATE USER IF NOT EXISTS 'papelaria'@'localhost' IDENTIFIED BY '1234';
GRANT ALL PRIVILEGES ON papers_please.* TO 'papelaria'@'localhost';