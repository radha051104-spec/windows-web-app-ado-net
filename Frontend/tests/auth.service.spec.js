describe('authService', function () {
  var authService, $httpBackend;

  beforeEach(module('studentApp'));

  beforeEach(inject(function (_authService_, _$httpBackend_) {
    authService = _authService_;
    $httpBackend = _$httpBackend_;
    $httpBackend.whenGET(/\.html$/).respond(200, '');   // route templates are not under test
    window.localStorage.clear();
  }));

  afterEach(function () {
    window.localStorage.clear();
  });

  it('stores the session and exposes the role after a successful login', function () {
    $httpBackend.expectPOST('/api/auth/login', { email: 'tina@test.com', password: 'secret1' })
      .respond(200, { token: 'abc123', name: 'Tina', email: 'tina@test.com', role: 'Teacher' });

    var result;
    authService.login({ email: 'tina@test.com', password: 'secret1' }).then(function (data) { result = data; });
    $httpBackend.flush();

    expect(result.token).toBe('abc123');
    expect(authService.isLoggedIn()).toBe(true);
    expect(authService.getRole()).toBe('Teacher');
    expect(authService.isTeacher()).toBe(true);
  });

  it('rejects and stays logged out when the API returns 401', function () {
    $httpBackend.expectPOST('/api/auth/login').respond(401, { message: 'Invalid email or password.' });

    var error;
    authService.login({ email: 'x@test.com', password: 'bad' }).catch(function (response) { error = response; });
    $httpBackend.flush();

    expect(error.status).toBe(401);
    expect(error.data.message).toBe('Invalid email or password.');
    expect(authService.isLoggedIn()).toBe(false);
  });

  it('treats a Student session as not a teacher', function () {
    window.localStorage.setItem('studentPortalSession',
      JSON.stringify({ token: 't', role: 'Student', name: 'Amy' }));

    expect(authService.isLoggedIn()).toBe(true);
    expect(authService.isTeacher()).toBe(false);
  });

  it('clears the session on logout', function () {
    window.localStorage.setItem('studentPortalSession', JSON.stringify({ token: 't', role: 'Teacher' }));

    authService.logout();

    expect(authService.isLoggedIn()).toBe(false);
    expect(authService.getToken()).toBeNull();
  });
});
