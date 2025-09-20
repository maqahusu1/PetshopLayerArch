function loadWishlist() {
    fetch('/wishlist/get')
        .then(response => response.json())
        .then(data => {
            let wishlistContainer = document.getElementById('wishlistContainer');
            data.forEach(item => {
                wishlistContainer.innerHTML += `<li>${item.name}</li>`;
            });
        })
}

document.addEventListener("DOMContentLoaded", function () {
    loadWishlist();
});



function addToWishlist(productId) {
    fetch('/wishlist/add/' + productId, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(response => {
            if (response.ok) {
                loadWishlist();
            } else if (response.status === 409) { // Conflict
                alert('This product is already in your wishlist.');
            } else {
                alert('Failed to add product to wishlist.');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            alert('An error occurred while adding the product to the wishlist.');
        });
}





function removeFromWishlist(productId, element) {
    fetch('/wishlist/remove/' + productId, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(response => {
            if (response.ok) {
                loadWishlist(); // Sepeti güncelle
                element.closest('tr').remove(); // Ürünü DOM'dan kaldır
            } else {
                // Hata durumunda yapılacak işlemler
                alert('Failed to remove product from basket.');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            alert('An error occurred while removing the product from the basket.');
        });
}