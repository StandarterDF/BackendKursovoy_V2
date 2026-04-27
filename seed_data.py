#!/usr/bin/env python3
"""
Скрипт для заполнения БД StudentActivitiesDb реалистичными данными.
Требуется: psycopg2-binary (pip install psycopg2-binary)
"""

import psycopg2
from datetime import datetime, timedelta
import random

# Настройки подключения к БД (как в appsettings.json)
DB_CONFIG = {
    "host": "localhost",
    "port": 5432,
    "database": "StudentActivitiesDb",
    "user": "postgres",
    "password": "16689527"
}

# Реалистичные данные для студентов
FIRST_NAMES_MALE = ["Александр", "Дмитрий", "Максим", "Андрей", "Сергей", "Иван", "Михаил", "Никита", "Евгений", "Артем", "Илья", "Алексей"]
FIRST_NAMES_FEMALE = ["Анна", "Елена", "Ольга", "Мария", "Светлана", "Наталья", "Екатерина", "Татьяна", "Оксана", "Ирина", "Дарья", "Юлия"]
LAST_NAMES_MALE = ["Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов", "Васильев", "Соколов", "Михайлов", "Новиков", "Федоров", "Морозов"]
LAST_NAMES_FEMALE = ["Иванова", "Петрова", "Сидорова", "Смирнова", "Кузнецова", "Попова", "Васильева", "Соколова", "Михайлова", "Новикова", "Федорова", "Морозова"]
MIDDLE_NAMES_MALE = ["Александрович", "Дмитриевич", "Максимович", "Андреевич", "Сергеевич", "Иванович", "Михайлович", "Никитич", "Евгеньевич", "Артемович", "Ильич", "Алексеевич"]
MIDDLE_NAMES_FEMALE = ["Александровна", "Дмитриевна", "Максимовна", "Андреевна", "Сергеевна", "Ивановна", "Михайловна", "Никитична", "Евгеньевна", "Артемовна", "Ильинична", "Алексеевна"]
GROUPS = ["ИТ-21", "ИТ-22", "ИТ-23", "ПИ-31", "ПИ-32", "ПИ-33", "ИС-41", "ИС-42", "ИС-43"]
COURSES = [1, 2, 3, 4]

# Данные для активностей
ACTIVITY_TITLES = {
    1: [  # Спорт
        "Чемпионат вуза по футболу", "Секция баскетбола", "Волейбол: турнир на кубок ректора",
        "Лыжная гонка \"Студенческая весна\"", "Йога для начинающих", "Тренажерный зал: свободный доступ"
    ],
    2: [  # Наука
        "Всероссийская научная конференция", "Олимпиада по программированию", "Семинар по машинному обучению",
        "Конкурс студенческих научных работ", "Хакатон \"Цифровой прорыв\"", "Лекция по квантовым технологиям"
    ],
    3: [  # Волонтерство
        "Помощь приюту для животных", "Экологическая акция \"Чистый город\"", "Волонтерство в доме престарелых",
        "Организация школьного турнира", "Сбор вещей для нуждающихся", "Благотворительная ярмарка"
    ],
    4: [  # Творчество
        "Театральная студия", "Вокальный кружок", "Конкурс \"Студенческая весна\"",
        "Выставка живописи студентов", "Танцевальный коллектив", "Киноклуб"
    ],
    5: [  # Общественная работа
        "Работа в студсовете", "Организация дня первокурсника", "Помощь в организации конференций",
        "Работа в профкоме", "Студенческое самоуправление", "Организация спортивных соревнований"
    ]
}

ACTIVITY_DESCRIPTIONS = {
    1: "Спортивные мероприятия для студентов всех курсов. Развитие физических качеств и командного духа.",
    2: "Научные мероприятия для развития исследовательских навыков и интеллектуального потенциала.",
    3: "Волонтерская деятельность для помощи обществу и развития социальной ответственности.",
    4: "Творческие мероприятия для самовыражения и развития креативных способностей.",
    5: "Общественная работа для развития лидерских качеств и организаторских навыков."
}

LOCATIONS = ["Спортзал №1", "Аудитория 301", "Главный холл", "Стадион", "Актовый зал", "Корпус Б, ауд. 205", "Библиотека", "Зал заседаний"]

def clear_tables(cursor):
    """Очистка таблиц перед заполнением (кроме ActivityType)"""
    print("Очистка таблиц...")
    cursor.execute("DELETE FROM \"StudentActivities\";")
    cursor.execute("DELETE FROM \"Activities\";")
    cursor.execute("DELETE FROM \"Students\";")
    # Сброс последовательностей (опционально, но помогает избежать проблем с Id)
    cursor.execute("ALTER SEQUENCE \"StudentActivities_Id_seq\" RESTART WITH 1;")
    cursor.execute("ALTER SEQUENCE \"Activities_Id_seq\" RESTART WITH 1;")
    cursor.execute("ALTER SEQUENCE \"Students_Id_seq\" RESTART WITH 1;")

def seed_students(cursor):
    """Добавление студентов"""
    print("Добавление студентов...")
    students = []
    student_id_counter = 1001
    
    for _ in range(15):  # 15 студентов
        gender = random.choice(["male", "female"])
        if gender == "male":
            first_name = random.choice(FIRST_NAMES_MALE)
            last_name = random.choice(LAST_NAMES_MALE)
            middle_name = random.choice(MIDDLE_NAMES_MALE)
        else:
            first_name = random.choice(FIRST_NAMES_FEMALE)
            last_name = random.choice(LAST_NAMES_FEMALE)
            middle_name = random.choice(MIDDLE_NAMES_FEMALE)
        
        group = random.choice(GROUPS)
        course = int(group.split("-")[1][0])  # Извлекаем курс из группы (ИТ-21 -> 2)
        student_num = f"S{student_id_counter}"
        student_id_counter += 1
        
        created_at = datetime.now() - timedelta(days=random.randint(30, 365))
        
        cursor.execute("""
            INSERT INTO "Students" ("FirstName", "LastName", "MiddleName", "Group", "Course", "StudentId", "CreatedAt")
            VALUES (%s, %s, %s, %s, %s, %s, %s)
            RETURNING "Id";
        """, (first_name, last_name, middle_name, group, course, student_num, created_at))
        
        student_id = cursor.fetchone()[0]
        students.append(student_id)
        print(f"  Добавлен студент: {last_name} {first_name} ({group}, {course} курс)")
    
    return students

def seed_activities(cursor):
    """Добавление активностей"""
    print("Добавление активностей...")
    activities = []
    
    for activity_type_id in range(1, 6):  # 5 типов активностей
        titles = ACTIVITY_TITLES[activity_type_id]
        for title in titles[:3]:  # По 3 активности каждого типа (всего 15)
            description = ACTIVITY_DESCRIPTIONS[activity_type_id]
            start_date = datetime.now() + timedelta(days=random.randint(-30, 60))  # От -30 до +60 дней от сегодня
            end_date = start_date + timedelta(days=random.randint(1, 7)) if random.choice([True, False]) else None
            max_participants = random.randint(10, 50)
            points = random.randint(1, 5)
            location = random.choice(LOCATIONS)
            is_active = random.choice([True, True, True, False])  # 75% активных
            created_at = datetime.now() - timedelta(days=random.randint(10, 60))
            
            cursor.execute("""
                INSERT INTO "Activities" ("Title", "Description", "ActivityTypeId", "StartDate", "EndDate", 
                                         "MaxParticipants", "Points", "Location", "IsActive", "CreatedAt")
                VALUES (%s, %s, %s, %s, %s, %s, %s, %s, %s, %s)
                RETURNING "Id";
            """, (title, description, activity_type_id, start_date, end_date, 
                  max_participants, points, location, is_active, created_at))
            
            activity_id = cursor.fetchone()[0]
            activities.append(activity_id)
            print(f"  Добавлена активность: {title} (тип: {activity_type_id}, баллы: {points})")
    
    return activities

def seed_student_activities(cursor, student_ids, activity_ids):
    """Добавление регистраций студентов на активности"""
    print("Добавление регистраций студентов на активности...")
    
    # Каждый студент регистрируется на 3-5 активностей
    for student_id in student_ids:
        # Выбираем случайные активности для студента
        num_activities = random.randint(3, 5)
        selected_activities = random.sample(activity_ids, min(num_activities, len(activity_ids)))
        
        for activity_id in selected_activities:
            # Проверяем, не зарегистрирован ли уже студент на эту активность
            cursor.execute("""
                SELECT 1 FROM "StudentActivities" 
                WHERE "StudentId" = %s AND "ActivityId" = %s;
            """, (student_id, activity_id))
            
            if cursor.fetchone() is None:
                # Случайный статус
                status = random.choice([
                    ("Registered", 0),
                    ("Confirmed", 1),
                    ("Completed", 2),
                    ("Completed", 2),  # Увеличиваем вероятность Completed
                    ("Cancelled", 3)
                ])
                status_name, status_value = status
                
                registration_date = datetime.now() - timedelta(days=random.randint(1, 30))
                
                # Если статус Completed, добавляем дату завершения и баллы
                completion_date = None
                earned_points = None
                comment = None
                
                if status_value == 2:  # Completed
                    completion_date = registration_date + timedelta(days=random.randint(1, 14))
                    # Получаем баллы за активность
                    cursor.execute("SELECT \"Points\" FROM \"Activities\" WHERE \"Id\" = %s;", (activity_id,))
                    activity_points = cursor.fetchone()[0]
                    earned_points = activity_points
                    comment = "Участие подтверждено"
                elif status_value == 3:  # Cancelled
                    comment = "Отмена по инициативе студента"
                
                cursor.execute("""
                    INSERT INTO "StudentActivities" ("StudentId", "ActivityId", "Status", "RegistrationDate", 
                                                   "CompletionDate", "EarnedPoints", "Comment")
                    VALUES (%s, %s, %s, %s, %s, %s, %s);
                """, (student_id, activity_id, status_value, registration_date, 
                      completion_date, earned_points, comment))
                
                print(f"  Студент {student_id} -> Активность {activity_id}: {status_name}")

def main():
    try:
        print("Подключение к БД...")
        conn = psycopg2.connect(**DB_CONFIG)
        conn.autocommit = False
        cursor = conn.cursor()
        
        # Очистка таблиц
        clear_tables(cursor)
        
        # Заполнение данными
        student_ids = seed_students(cursor)
        activity_ids = seed_activities(cursor)
        seed_student_activities(cursor, student_ids, activity_ids)
        
        # Фиксация изменений
        conn.commit()
        print("\nДанные успешно добавлены в БД!")
        
        # Вывод статистики
        cursor.execute("SELECT COUNT(*) FROM \"Students\";")
        print(f"Студентов: {cursor.fetchone()[0]}")
        cursor.execute("SELECT COUNT(*) FROM \"Activities\";")
        print(f"Активностей: {cursor.fetchone()[0]}")
        cursor.execute("SELECT COUNT(*) FROM \"StudentActivities\";")
        print(f"Регистраций: {cursor.fetchone()[0]}")
        
    except psycopg2.Error as e:
        print(f"Ошибка PostgreSQL: {e}")
        if conn:
            conn.rollback()
    except Exception as e:
        print(f"Общая ошибка: {e}")
    finally:
        if cursor:
            cursor.close()
        if conn:
            conn.close()
        print("Работа скрипта завершена.")

if __name__ == "__main__":
    # Проверка наличия psycopg2
    try:
        import psycopg2
    except ImportError:
        print("Ошибка: библиотека psycopg2 не установлена.")
        print("Установите её командой: pip install psycopg2-binary")
        exit(1)
    
    main()
