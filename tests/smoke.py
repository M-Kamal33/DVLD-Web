"""End to end check of the API against a fresh copy of Database/DVLD.sql."""
import datetime, http.cookiejar, json, urllib.error, urllib.request

BASE = "http://localhost:5080/api"
opener = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))


def call(method, path, body=None, expect=200):
    data = json.dumps(body).encode() if body is not None else None
    request = urllib.request.Request(BASE + path, data, {"Content-Type": "application/json"}, method=method)
    try:
        with opener.open(request) as response:
            status, text = response.status, response.read().decode()
    except urllib.error.HTTPError as error:
        status, text = error.code, error.read().decode()
    print(method, path, status)
    assert status == expect, f"expected {expect}, got {status}: {text[:500]}"
    return json.loads(text) if text else None


call("GET", "/people", expect=401)
call("POST", "/auth/login", {"userName": "Msaqer77", "password": "wrong"}, expect=401)
call("POST", "/auth/login", {"userName": "Msaqer77", "password": "12345"})
assert all("Password" not in u for u in call("GET", "/users"))
for path in ["/countries", "/license-classes", "/application-types", "/test-types", "/people",
             "/drivers", "/local-applications", "/international-licenses", "/detained-licenses"]:
    assert call("GET", path), path + " is empty"

person = {"nationalNo": "API1", "firstName": "Test", "secondName": "Api", "thirdName": "", "lastName": "User",
          "dateOfBirth": "1995-01-01", "gendor": 0, "address": "Street", "phone": "000", "email": "",
          "nationalityCountryId": 90}
pid = call("POST", "/people", person)["personID"]
call("POST", "/people", person, expect=409)
call("PUT", f"/people/{pid}", {**person, "phone": "111"})

app = call("POST", "/local-applications", {"personId": pid, "licenseClassId": 3})["localDrivingLicenseApplicationID"]
call("POST", "/local-applications", {"personId": pid, "licenseClassId": 3}, expect=409)
today = datetime.date.today().isoformat()


def schedule(test, expect=200):
    return call("POST", f"/local-applications/{app}/tests/{test}/appointments", {"date": today}, expect)


def result(appointment, passed, expect=200):
    return call("POST", f"/appointments/{appointment}/result", {"passed": passed, "notes": ""}, expect)


schedule(2, expect=409)
first = schedule(1)["testAppointmentID"]
schedule(1, expect=409)
result(first, False)
result(first, True, expect=409)
retake = schedule(1)
assert retake["retakeTestApplicationID"] > 0
result(retake["testAppointmentID"], True)
for test in (2, 3):
    result(schedule(test)["testAppointmentID"], True)
assert call("GET", f"/local-applications/{app}")["passedTests"] == 3

lic = call("POST", f"/local-applications/{app}/license", {"notes": ""})["licenseId"]
assert call("GET", f"/licenses/{lic}")["isActive"]
call("POST", f"/licenses/{lic}/renew", {"notes": ""}, expect=409)
call("POST", f"/licenses/{lic}/detain", {"fineFees": 50})
call("POST", f"/licenses/{lic}/international", expect=409)
call("POST", f"/licenses/{lic}/release")
assert not call("GET", f"/licenses/{lic}")["isDetained"]
call("POST", f"/licenses/{lic}/international")
new = call("POST", f"/licenses/{lic}/replace", {"reason": "lost"})
assert new["isActive"] and not call("GET", f"/licenses/{lic}")["isActive"]
call("DELETE", f"/people/{pid}", expect=409)
call("POST", "/auth/logout", expect=204)
call("GET", "/people", expect=401)
print("All checks passed.")
