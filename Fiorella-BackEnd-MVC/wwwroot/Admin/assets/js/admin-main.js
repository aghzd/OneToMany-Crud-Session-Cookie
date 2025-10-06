"use strict";



//Delete Categories
let deleteBtns = document.querySelectorAll(".delete-btn");

deleteBtns.forEach(btn => {
    btn.addEventListener("click", function () {
        let id = parseInt(this.getAttribute("data-id"));
        fetch(`/admin/category/delete/${id}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            }
        })
            .then(response => {
                if (response.ok) {
                   btn.parentNode.parentNode.remove();
                }
                else {
                    alert("Delete failed.");
                }
            })
    }); 
});


//Delete Sliders
let deleteSliderBtns = document.querySelectorAll(".delete-slider-btn");

deleteSliderBtns.forEach(btn => {
    btn.addEventListener("click", function () {
        let id = parseInt(this.getAttribute("data-id"));
        fetch(`/admin/slider/delete/${id}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            }
        })
            .then(response => {
                if (response.ok) {
                    btn.parentNode.parentNode.remove();
                }
                else {
                    alert("Delete failed.");
                }
            })
    });
});