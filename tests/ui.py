"""Drives the web interface in a real browser against the running API."""
from playwright.sync_api import sync_playwright, expect

with sync_playwright() as p:
    browser = p.chromium.launch()
    page = browser.new_page(viewport={"width": 1280, "height": 800})
    errors = []
    page.on("pageerror", lambda e: errors.append(str(e)))
    page.on("dialog", lambda d: d.accept())

    page.goto("http://localhost:5080/")
    page.locator("[name=userName]").fill("Msaqer77")
    page.locator("[name=password]").fill("12345")
    page.locator(".login button").click()
    expect(page.locator(".stats a")).to_have_count(4)
    page.screenshot(path="home.png")

    for name in ["people", "applications", "drivers", "international", "detained", "users"]:
        page.goto(f"http://localhost:5080/#{name}")
        expect(page.locator("#nav a.on")).to_have_attribute("href", f"#{name}")
        expect(page.locator("tbody tr").first).to_be_visible()

    # Add a person through the form.
    page.goto("http://localhost:5080/#people")
    page.get_by_role("button", name="إضافة").click()
    dialog = page.locator("dialog")
    for field, value in {"nationalNo": "UI1", "firstName": "Web", "secondName": "Test", "lastName": "User",
                         "dateOfBirth": "1995-01-01", "phone": "000", "address": "Street"}.items():
        dialog.locator(f"[name={field}]").fill(value)
    dialog.get_by_role("button", name="حفظ").click()
    expect(page.locator("tbody")).to_contain_text("UI1")
    person = page.locator("tbody tr", has_text="UI1").locator("td").first.inner_text()

    # Apply for a license, pass the vision test.
    page.goto("http://localhost:5080/#applications")
    page.locator("[name=personId]").fill(person)
    page.locator("[name=licenseClassId]").select_option("3")
    page.get_by_role("button", name="حفظ").click()
    expect(page.locator("dl")).to_contain_text("0 / 3")
    page.get_by_role("button", name="حفظ").click()
    page.get_by_role("button", name="ناجح").click()
    expect(page.locator("dl")).to_contain_text("1 / 3")
    page.screenshot(path="application.png", full_page=True)

    page.get_by_role("button", name="خروج").click()
    expect(page.locator(".login")).to_be_visible()
    assert not errors, errors
    browser.close()
print("UI checks passed.")
