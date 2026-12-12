// Turkce ondalik virgul (ornek: 4,5 veya 450,50) jQuery Validate destegi
if (window.jQuery && jQuery.validator) {
    jQuery.validator.methods.number = function (value, element) {
        return this.optional(element) || /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/.test(value);
    };

    jQuery.validator.methods.range = function (value, element, param) {
        var deger = parseFloat(value.replace(/\./g, "").replace(",", "."));
        return this.optional(element) || (!isNaN(deger) && deger >= param[0] && deger <= param[1]);
    };
}
