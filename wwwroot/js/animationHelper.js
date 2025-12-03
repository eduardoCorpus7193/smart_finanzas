window.animationHelper = {
  restartAnimation: function (element, className) {
    if (!element) return;
    element.classList.remove(className);
    // Forzar reflow para reiniciar la animación
    void element.offsetWidth;
    element.classList.add(className);
  }
};