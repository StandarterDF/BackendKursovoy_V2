#!/usr/bin/env python3
import requests
import json
import sys
import time

BASE_URL = "http://localhost:5128/api"

ts = int(time.time())
ADMIN_USER = f"admin_{ts}"
ADMIN_PASS = "AdminPass123!"
USER_USER = f"user_{ts}"
USER_PASS = "UserPass456!"

PASS = True

def log_pass(test_name):
    print(f"\033[92m[PASS]\033[0m {test_name}")

def log_fail(test_name, details=""):
    global PASS
    PASS = False
    if details:
        print(f"\033[91m[FAIL]\033[0m {test_name} ({details})")
    else:
        print(f"\033[91m[FAIL]\033[0m {test_name}")

def log_test(header):
    print(f"\n{'='*30}\nTEST: {header}\n{'='*30}")

def auth_headers(token):
    return {"Authorization": f"Bearer {token}", "Content-Type": "application/json"}

# 0. Проверка сервера
log_test("0. Доступность сервера")
try:
    r = requests.get(f"{BASE_URL}/students", timeout=3)
    if r.status_code == 401:
        log_pass("Сервер запущен (требуется авторизация)")
    else:
        log_fail("Проверка сервера", f"Неожиданный код {r.status_code}")
except Exception as e:
    log_fail("Сервер не запущен", str(e))
    sys.exit(1)

# 1. Регистрация пользователей и получение токенов
log_test("1. Регистрация и вход пользователей")

def register_and_login(username, password, email):
    # Попытка регистрации
    try:
        r = requests.post(f"{BASE_URL}/auth/register",
                         json={"userName": username, "password": password, "email": email},
                         timeout=5)
        if r.status_code == 200:
            print(f"  [DEBUG] Успешная регистрация для {username}")
        else:
            print(f"  [DEBUG] Статус регистрации для {username}: {r.status_code} - {r.text[:100]}")
    except Exception as e:
        print(f"  [DEBUG] Ошибка регистрации для {username}: {e}")

    # Вход в систему
    try:
        r = requests.post(f"{BASE_URL}/auth/login",
                         json={"userName": username, "password": password},
                         timeout=5)
        if r.status_code == 200:
            print(f"  [DEBUG] Успешный вход для {username}")
            return r.json().get("token", ""), r.json().get("roles", [])
        else:
            print(f"  [DEBUG] Статус входа для {username}: {r.status_code} - {r.text[:100]}")
    except Exception as e:
        print(f"  [DEBUG] Ошибка входа для {username}: {e}")

    return "", []

# Используем уникальные email, чтобы избежать конфликтов
admin_email = f"admin_{ts}@test.com"
user_email = f"user_{ts}@test.com"

admin_token, admin_roles = register_and_login(ADMIN_USER, ADMIN_PASS, admin_email)
user_token, user_roles = register_and_login(USER_USER, USER_PASS, user_email)

if admin_token:
    log_pass(f"Администратор вошел в систему (роли: {admin_roles})")
else:
    log_fail("Ошибка входа администратора")

if user_token:
    log_pass(f"Пользователь вошел в систему (роли: {user_roles})")
else:
    log_fail("Ошибка входа пользователя")

# 2. Тест без токена (ожидается 401)
log_test("2. Тест без токена (ожидается 401)")
r = requests.get(f"{BASE_URL}/students")
if r.status_code == 401:
    log_pass("Доступ без токена запрещен")
else:
    log_fail("Тест без токена", f"Получен {r.status_code}")

# 3. Тест с недействительным токеном (ожидается 401)
log_test("3. Тест с недействительным токеном (ожидается 401)")
headers = {"Authorization": "Bearer invalid.token.here"}
r = requests.get(f"{BASE_URL}/students", headers=headers)
if r.status_code == 401:
    log_pass("Недействительный токен отклонен")
else:
    log_fail("Тест недействительного токена", f"Получен {r.status_code}")

# 4. API студентов - Чтение
log_test("4. API студентов - доступ на чтение")
for token, role_name in [(admin_token, "Администратор"), (user_token, "Пользователь")]:
    if not token:
        continue
    h = auth_headers(token)

    # GET всех студентов
    r = requests.get(f"{BASE_URL}/students", headers=h)
    if r.status_code == 200:
        log_pass(f"{role_name} может получить список студентов")
    else:
        log_fail(f"{role_name} получение списка студентов", f"Получен {r.status_code}")

    # GET студента по ID
    r = requests.get(f"{BASE_URL}/students/1", headers=h)
    if r.status_code == 200:
        log_pass(f"{role_name} может получить студента по ID")
    else:
        log_fail(f"{role_name} получение студента", f"Получен {r.status_code}")

# 5. API студентов - Запись (администратору разрешено, пользователю запрещено)
log_test("5. API студентов - доступ на запись")
new_student = {
    "firstName": "TestStudent",
    "lastName": "Automated",
    "middleName": "Test",
    "group": "TS-01",
    "course": 1,
    "studentId": f"TS_{ts}"
}

if admin_token:
    h = auth_headers(admin_token)
    # POST (создание)
    r = requests.post(f"{BASE_URL}/students", json=new_student, headers=h)
    if r.status_code in [200, 201]:
        log_pass("Администратор может создать студента")
        created_id = r.json().get("id", 1)
    else:
        log_fail("Администратор создание студента", f"Получен {r.status_code}")
        created_id = 1

    # PUT (обновление)
    update_data = new_student.copy()
    update_data["id"] = created_id
    update_data["firstName"] = "Updated"
    r = requests.put(f"{BASE_URL}/students/{created_id}", json=update_data, headers=h)
    if r.status_code == 204:
        log_pass("Администратор может обновить данные студента")
    else:
        log_fail("Администратор обновление студента", f"Получен {r.status_code}")

    # DELETE (удаление)
    r = requests.delete(f"{BASE_URL}/students/{created_id}", headers=h)
    if r.status_code in [200, 204]:
        log_pass("Администратор может удалить студента")
    else:
        log_fail("Администратор удаление студента", f"Получен {r.status_code}")

if user_token:
    h = auth_headers(user_token)
    # POST (должно завершиться с 403)
    r = requests.post(f"{BASE_URL}/students", json=new_student, headers=h)
    if r.status_code == 403:
        log_pass("Пользователю запрещено создание студента")
    else:
        log_fail("Пользователь ограничение на создание", f"Получен {r.status_code}")

    # PUT (должно завершиться с 403)
    r = requests.put(f"{BASE_URL}/students/1", json=new_student, headers=h)
    if r.status_code == 403:
        log_pass("Пользователю запрещено обновление студента")
    else:
        log_fail("Пользователь ограничение на обновление", f"Получен {r.status_code}")

    # DELETE (должно завершиться с 403)
    r = requests.delete(f"{BASE_URL}/students/1", headers=h)
    if r.status_code == 403:
        log_pass("Пользователю запрещено удаление студента")
    else:
        log_fail("Пользователь ограничение на удаление", f"Получен {r.status_code}")

log_test("6. API мероприятий")
if admin_token:
    h = auth_headers(admin_token)
    r = requests.get(f"{BASE_URL}/activities", headers=h)
    if r.status_code == 200:
        log_pass("Администратор может получить список мероприятий")
    else:
        log_fail("Администратор получение списка мероприятий", f"Получен {r.status_code}")

    new_activity = {
        "title": "Test Activity",
        "description": "Created by test script",
        "activityTypeId": 1,
        "startDate": "2026-06-01T10:00:00",
        "maxParticipants": 50,
        "points": 5,
        "location": "Test Location",
        "isActive": True
    }
    r = requests.post(f"{BASE_URL}/activities", json=new_activity, headers=h)
    if r.status_code in [200, 201]:
        log_pass("Администратор может создать мероприятие")
        act_id = r.json().get("id", 1)
    else:
        log_fail("Администратор создание мероприятия", f"Получен {r.status_code}")
        act_id = 1

    new_activity["id"] = act_id
    new_activity["title"] = "Updated Activity"
    r = requests.put(f"{BASE_URL}/activities/{act_id}", json=new_activity, headers=h)
    if r.status_code == 204:
        log_pass("Администратор может обновить мероприятие")
    else:
        log_fail("Администратор обновление мероприятия", f"Получен {r.status_code}")

    r = requests.delete(f"{BASE_URL}/activities/{act_id}", headers=h)
    if r.status_code in [200, 204]:
        log_pass("Администратор может удалить мероприятие")
    else:
        log_fail("Администратор удаление мероприятия", f"Получен {r.status_code}")

if user_token:
    h = auth_headers(user_token)
    r = requests.get(f"{BASE_URL}/activities/1", headers=h)
    if r.status_code == 200:
        log_pass("Пользователь может получить мероприятие по ID")
    else:
        log_fail("Пользователь получение мероприятия", f"Получен {r.status_code}")

# 7. API регистраций студентов на мероприятия
log_test("7. API регистраций студентов на мероприятия")
if admin_token:
    h = auth_headers(admin_token)
    r = requests.get(f"{BASE_URL}/studentactivities", headers=h)
    if r.status_code == 200:
        log_pass("Администратор может получить список регистраций")
    else:
        log_fail("Администратор получение списка регистраций", f"Получен {r.status_code}")

    r = requests.get(f"{BASE_URL}/studentactivities/student/1", headers=h)
    if r.status_code == 200:
        log_pass("Администратор может получить регистрации студента")
    else:
        log_fail("Администратор регистрации студента", f"Получен {r.status_code}")

    r = requests.post(f"{BASE_URL}/studentactivities/register",
                     json={"studentId": 1, "activityId": 1}, headers=h)
    if r.status_code in [200, 201]:
        log_pass("Администратор может зарегистрировать студента на мероприятие")
        reg_id = r.json().get("id", 1)
    else:
        if "already" in r.text.lower():
            log_pass("Попытка регистрации (уже зарегистрирован)")
            reg_id = 1
        else:
            log_fail("Администратор регистрация студента", f"Получен {r.status_code}")
            reg_id = 1

    r = requests.put(f"{BASE_URL}/studentactivities/{reg_id}/confirm", headers=h)
    if r.status_code in [200, 204]:
        log_pass("Администратор может подтвердить участие")
    else:
        log_fail("Администратор подтверждение участия", f"Получен {r.status_code}")

if user_token:
    h = auth_headers(user_token)
    r = requests.get(f"{BASE_URL}/studentactivities/activity/1", headers=h)
    if r.status_code == 200:
        log_pass("Пользователь может получить список студентов на мероприятии")
    else:
        log_fail("Пользователь студенты на мероприятии", f"Получен {r.status_code}")

# 8. API отчетов
log_test("8. API отчетов")
if admin_token:
    h = auth_headers(admin_token)
    for endpoint, name in [
        ("/reports/student-ranking", "рейтинг студентов"),
        ("/reports/activity-stats", "статистика мероприятий"),
        ("/reports/top-students?count=5", "топ студентов"),
        ("/reports/student/1/summary", "сводка по студенту")
    ]:
        r = requests.get(f"{BASE_URL}{endpoint}", headers=h)
        if r.status_code == 200:
            log_pass(f"Администратор может получить {name}")
        else:
            log_fail(f"Администратор {name}", f"Получен {r.status_code}")

if user_token:
    h = auth_headers(user_token)
    r = requests.get(f"{BASE_URL}/reports/student-ranking", headers=h)
    if r.status_code == 200:
        log_pass("Пользователь может получить рейтинг студентов")
    else:
        log_fail("Пользователь рейтинг студентов", f"Получен {r.status_code}")

print(f"\n{'='*30}")
if PASS:
    print("\033[92mВсе тесты пройдены!\033[0m")
else:
    print("\033[93mНекоторые тесты не пройдены.\033[0m")
print("=" * 30)