'use strict';

/**
 * Drags a DOM element and updates its position.
 * @param {HTMLElement} element - The DOM element to be dragged.
 * @param {Object} options - Configuration for the drag action.
 * @param {number} options.x - The change in the x position.
 * @param {number} options.y - The change in the y position.
 */
function dragElement(element, options) {
    if (!(element instanceof HTMLElement)) {
        console.error('Invalid DOM element provided.');
        return;
    }

    const initialPosition = {
        top: element.offsetTop,
        left: element.offsetLeft
    };

    const newPosition = {
        top: initialPosition.top + (options.y || 0),
        left: initialPosition.left + (options.x || 0)
    };

    // Using jQuery to animate the drag
    $(element).animate(
        {
            top: newPosition.top + 'px',
            left: newPosition.left + 'px'
        },
        {
            duration: 300,
            easing: 'swing',
            complete: function() {
                console.log('Element dragged successfully.');
            },
            fail: function() {
                console.error('Failed to drag element.');
            }
        }
    );
}

// Example usage:
// dragElement(document.getElementById('myElement'), {x: 100, y: 50});

