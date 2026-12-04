describe('authInterceptor (JWT header)', function () {
  var courseService, $httpBackend;

  beforeEach(module('studentApp'));

  beforeEach(inject(function (_courseService_, _$httpBackend_) {
    courseService = _courseService_;
    $httpBackend = _$httpBackend_;
    $httpBackend.whenGET(/\.html$/).respond(200, '');
    window.localStorage.clear();
  }));

  afterEach(function () {
    window.localStorage.clear();
  });

  it('adds the Bearer token to requests when logged in', function () {
    window.localStorage.setItem('studentPortalSession', JSON.stringify({ token: 'my-jwt', role: 'Teacher' }));
    $httpBackend.expectGET('/api/courses', function (headers) {
      return headers.Authorization === 'Bearer my-jwt';
    }).respond(200, []);

    courseService.getAll();
    $httpBackend.flush();
  });

  it('sends no Authorization header when logged out', function () {
    $httpBackend.expectGET('/api/courses', function (headers) {
      return headers.Authorization === undefined;
    }).respond(200, []);

    courseService.getAll();
    $httpBackend.flush();
  });

  it('logs the user out when the API answers 401', inject(function (authService) {
    window.localStorage.setItem('studentPortalSession', JSON.stringify({ token: 'expired', role: 'Student' }));
    $httpBackend.expectGET('/api/courses').respond(401, {});

    courseService.getAll().catch(function () {});
    $httpBackend.flush();

    expect(authService.isLoggedIn()).toBe(false);
  }));
});
