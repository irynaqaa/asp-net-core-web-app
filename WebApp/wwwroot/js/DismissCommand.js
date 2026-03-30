function dismiss(subject = null, options = {}) {
    try {
        // Check if the subject is provided
        if (subject !== null) {
            // Check if the element exists in the DOM
            if ($(subject).length) {
                // Remove the element from the DOM or hide it based on the requirement
                if (options.hide) {
                    $(subject).hide(options.duration);
                } else {
                    $(subject).remove();
                }
            } else {
                console.error(`Element with subject '${subject}' not found in the DOM.`);
                // Optional: display a notification to the user
                alert(`Element not found: ${subject}`);
            }
        } else {
            // Execute default dismissal action if subject is null
            const defaultModal = '#defaultModal';
            if ($(defaultModal).length) {
                $(defaultModal).hide(options.duration);
            } else {
                console.error(`Default element '${defaultModal}' not found in the DOM.`);
                alert(`Default element not found: ${defaultModal}`);
            }
        }
    } catch (error) {
        console.error('Error during dismissal action:', error);
    }
}

// Export the dismiss function if required
// export { dismiss };
