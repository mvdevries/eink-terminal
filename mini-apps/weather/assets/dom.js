(function () {
  var SVG_NS = 'http://www.w3.org/2000/svg';

  function applyStyle(el, value) {
    if (typeof value === 'string') {
      el.style.cssText = value;
      return;
    }
    Object.keys(value).forEach(function (name) {
      el.style.setProperty(name, value[name]);
    });
  }

  function build(namespace, tag, attributes, children) {
    var el = namespace ? document.createElementNS(namespace, tag) : document.createElement(tag);
    Object.keys(attributes || {}).forEach(function (name) {
      var value = attributes[name];
      if (value === null || value === undefined || value === false) {
        return;
      }
      if (name === 'style') {
        applyStyle(el, value);
      } else if (name === 'text') {
        el.textContent = String(value);
      } else {
        el.setAttribute(name, String(value));
      }
    });
    (children || []).forEach(function (child) {
      if (child === null || child === undefined || child === false) {
        return;
      }
      el.appendChild(typeof child === 'object' ? child : document.createTextNode(String(child)));
    });
    return el;
  }

  window.dom = {
    h: function (tag, attributes, children) {
      return build(null, tag, attributes, children);
    },
    s: function (tag, attributes, children) {
      return build(SVG_NS, tag, attributes, children);
    },
    clear: function (el) {
      while (el.firstChild) {
        el.removeChild(el.firstChild);
      }
    },
    byId: function (id) {
      return document.getElementById(id);
    },
    formatNumber: function (value) {
      return window.settings && window.settings.locale === 'nl' ? String(value).replace('.', ',') : String(value);
    }
  };
})();
