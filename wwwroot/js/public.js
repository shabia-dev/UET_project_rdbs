
const CART_KEY = "emberTableCart";

function getCart() {
    try {
        return JSON.parse(sessionStorage.getItem(CART_KEY)) || [];
    } catch {
        return [];
    }
}

function saveCart(cart) {
    sessionStorage.setItem(CART_KEY, JSON.stringify(cart));
    updateCartCount();
}

function addToCart(id, name, price, image) {
    id = Number(id);

    const cart = getCart();
    const existing = cart.find(item => Number(item.id) === id);

    if (existing) {
        existing.quantity += 1;
    } else {
        cart.push({
            id: id,
            name: name,
            price: Number(price),
            image: image,
            quantity: 1
        });
    }

    saveCart(cart);
    renderCart();
    showCartToast(name + " added to your cart!");
}
function showCartToast(message) {
    let toast = document.getElementById("cart-toast");

    if (!toast) {
        toast = document.createElement("div");
        toast.id = "cart-toast";
        toast.className = "cart-toast";
        document.body.appendChild(toast);
    }

    toast.textContent = message;

    toast.classList.remove("show");

    // Restart the animation if another item is added.
    void toast.offsetWidth;

    toast.classList.add("show");

    clearTimeout(window.cartToastTimer);

    window.cartToastTimer = setTimeout(() => {
        toast.classList.remove("show");
    }, 2200);
}

function updateCartCount() {
    const count = getCart().reduce(
        (total, item) => total + item.quantity,
        0
    );

    document.querySelectorAll(".cart-count").forEach(element => {
        element.textContent = count;
    });
}

function renderCart() {
    const container = document.getElementById("cart-items");
    const totalElement = document.getElementById("cart-total");

    if (!container || !totalElement) return;

    const cart = getCart();

    if (cart.length === 0) {
        container.innerHTML = `
            <div class="empty-message">
                <h2>Your cart is empty.</h2>
                <p>Explore our menu and discover something delicious.</p>
                <a class="btn-gold" href="/Home/Menu">Explore Menu</a>
            </div>`;

        totalElement.textContent = "Rs 0";
        return;
    }

    let total = 0;

    container.innerHTML = cart.map(item => {
        const subtotal = item.price * item.quantity;
        total += subtotal;

        return `
            <div class="cart-item">
                <div>
                    <h3>${escapeHtml(item.name)}</h3>
                    <p>Rs ${item.price.toLocaleString()} each</p>
                    <div>
                        <button type="button"
                            onclick="changeQuantity(${Number(item.id)}, -1)">−</button>

                        <span>${item.quantity}</span>

                        <button type="button"
                            onclick="changeQuantity(${Number(item.id)}, 1)">+</button>

                        <button type="button"
                            onclick="removeFromCart(${Number(item.id)})">Remove</button>
                    </div>
                </div>

                <strong>Rs ${subtotal.toLocaleString()}</strong>
            </div>`;
    }).join("");

    totalElement.textContent = "Rs " + total.toLocaleString();
}

function escapeHtml(value) {
    const element = document.createElement("span");
    element.textContent = value;
    return element.innerHTML;
}

function changeQuantity(id, change) {
    id = Number(id);

    const cart = getCart();
    const item = cart.find(item => Number(item.id) === id);

    if (!item) return;

    item.quantity += change;

    if (item.quantity <= 0) {
        removeFromCart(id);
        return;
    }

    if (item.quantity > 50) {
        item.quantity = 50;
    }

    saveCart(cart);
    renderCart();
}

function removeFromCart(id) {
    id = Number(id);

    const cart = getCart().filter(
        item => Number(item.id) !== id
    );

    saveCart(cart);
    renderCart();
}

function prepareCheckout() {
    const cart = getCart();

    if (cart.length === 0) {
        alert("Your cart is empty.");
        return false;
    }

    const container = document.getElementById("checkout-items");

    if (!container) return false;

    container.innerHTML = "";

    cart.forEach((item, index) => {
        const idInput = document.createElement("input");
        idInput.type = "hidden";
        idInput.name = `Items[${index}].MenuItemId`;
        idInput.value = item.id;

        const quantityInput = document.createElement("input");
        quantityInput.type = "hidden";
        quantityInput.name = `Items[${index}].Quantity`;
        quantityInput.value = item.quantity;

        container.appendChild(idInput);
        container.appendChild(quantityInput);
    });

    return true;
}

function toggleDeliveryAddress() {
    const type = document.getElementById("OrderType");
    const address = document.getElementById("delivery-address");

    if (!type || !address) return;

    address.style.display =
        type.value === "Delivery" ? "block" : "none";
}

document.addEventListener("DOMContentLoaded", () => {
    updateCartCount();
    renderCart();
    toggleDeliveryAddress();

    const orderType = document.getElementById("OrderType");

    if (orderType) {
        orderType.addEventListener("change", toggleDeliveryAddress);
    }

    const checkoutForm = document.getElementById("checkout-form");

    if (checkoutForm) {
        checkoutForm.addEventListener("submit", event => {
            if (!prepareCheckout()) {
                event.preventDefault();
            }
        });
    }
});