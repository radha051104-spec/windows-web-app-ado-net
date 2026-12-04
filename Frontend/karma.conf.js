// Karma runs the Jasmine specs in a real (headless) Chrome browser.
module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine'],
    files: [
      'node_modules/angular/angular.js',
      'node_modules/angular-route/angular-route.js',
      'node_modules/angular-mocks/angular-mocks.js',
      'app/js/app.js',          // module definition must load first
      'app/js/**/*.js',
      'tests/**/*.spec.js',
      { pattern: 'app/views/*.html', included: false, served: true }   // lets the DOM test read courses.html
    ],
    browsers: ['ChromeHeadlessNoSandbox'],
    customLaunchers: {
      ChromeHeadlessNoSandbox: { base: 'ChromeHeadless', flags: ['--no-sandbox'] }
    },
    reporters: ['progress'],
    singleRun: true
  });
};