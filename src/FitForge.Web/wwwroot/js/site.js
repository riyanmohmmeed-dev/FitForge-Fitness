// FitForge — minimal interactivity
document.querySelectorAll('.ff-body-card').forEach(function (el) {
  el.addEventListener('click', function () { el.classList.add('active'); });
});
