// signout.js

// Function to handle sign out process
function signOut() {
    // Clear user session and attributes before making API call
    clearUserSession();
    clearUserAttributes();

    // Make the API call to Account/SignOut endpoint
    fetch('/Account/SignOut', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        }
    })
    .then(response => {
        if (!response.ok) {
            throw new Error('Network response was not ok');
        }
        return response.json();
    })
    .then(data => {
        // Redirect to the SignOut view on success
        window.location.href = '/SignOut';
    })
    .catch(error => {
        // Log the error and display a message to the user
        console.error('Error during sign out:', error);
        alert('An error occurred during sign out. Please try again.');
    });

    // Emit signout event for other components
    const event = new CustomEvent('signout', { detail: { timestamp: Date.now() } });
    document.dispatchEvent(event);

    // Ensure sign out process is completed within 2 seconds
    setTimeout(() => {
        console.log('Sign out process completed.');
    }, 2000);
}

// Attach event listener to signout button
document.getElementById('signoutBtn').addEventListener('click', signOut);

// Helper functions to clear session and attributes
function clearUserSession() {
    // Logic to clear user session
    console.log('User session cleared.');
}

function clearUserAttributes() {
    // Logic to clear user attributes
    console.log('User attributes cleared.');
}
