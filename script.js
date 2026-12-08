// let heading = document.querySelector("#heading");
// let btn = document.querySelector("#btn");

// btn.addEventListener("click", function() {

//     heading.style.color = "green";
//     heading.style.fontSize = "40px";

// });
// let bttn= document.getElementById("btn");
// let msg = document.getElementById("msg");
// btn.onclick = function() {
//     msg.textContent = "Button clicked!";
// }

// let btn=document.getElementById("btn");
// let msg=document.getElementById("msg");
// btn.addEventListener("click",function()
// {
//     msg.textContent = "Button clicked!";
// });
// btn.addEventListener("click",function() 
// {
//     console.log("button pressed");
// })

let input = document.getElementById("nameInput");
let output = document.getElementById("count");

input.addEventListener("input", function() {
   count.textContent = input.value.length;
});