(function () {
  'use strict';

  // Turns an $http error response into one readable sentence
  angular.module('studentApp').factory('apiError', function () {
    return {
      message: function (response, fallback) {
        var data = response && response.data;
        if (data && data.message) { return data.message; }
        if (data && data.errors) {
          var first = Object.keys(data.errors)[0];
          if (first && data.errors[first].length) { return data.errors[first][0]; }
        }
        if (data && data.title) { return data.title; }
        return fallback;
      }
    };
  });
})();
