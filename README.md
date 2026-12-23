# Task Management – C# Windows Forms

### A simple desktop application for managing tasks using CheckedListBox, ListBox, and event-driven programming.

## Overview

This project is a C# Windows Forms application that demonstrates how to work with different list controls to manage and organize tasks.

Users can add tasks to a checklist, select multiple tasks, and assign the selected tasks to a separate To-Do list.

The application also demonstrates basic Windows Forms UI customization and event handling.

<img width="849" height="499" alt="Screenshot 2026-12-23 103220" src="https://github.com/user-attachments/assets/6b23194b-6d43-4520-ac87-a876f4368bfd" />


## Features

### 1. Task Management

- Add new tasks through a TextBox.
- Display available tasks in a CheckedListBox.
- Select multiple tasks using checkboxes.
- Validate task input before adding it.
- Display a confirmation message after adding a task.

### 2. Task Assignment

- Retrieve all checked items from the CheckedListBox.
- Transfer selected tasks to the To-Do ListBox.
- Clear the previous To-Do list before assigning new tasks.

### 3. User Interface Customization

- Customize the form background and typography.
- Apply consistent fonts and colors to controls.
- Customize button colors and flat styles.
- Improve button interaction using hand cursors.
- Configure ListBox selection to support multiple selections.

## Windows Forms Controls

| Control | Purpose |
|---|---|
| `CheckedListBox` | Display tasks and allow users to select multiple items. |
| `ListBox` | Display assigned tasks. |
| `TextBox` | Accept new task descriptions. |
| `Button` | Add tasks and assign selected tasks. |
| `Label` | Display titles and section headings. |
| `MessageBox` | Provide feedback about task creation. |

## Technical Implementation

### SetupUI()

A dedicated method responsible for customizing the form and its controls.

It configures:
- Form appearance and window behavior.
- Fonts and foreground colors.
- List control borders.
- Button styling.
- Control dimensions.
- ListBox selection mode.

### AddTask()

Handles task creation by:
- Reading the TextBox value.
- Validating that the input is not empty or whitespace.
- Adding the task to the CheckedListBox.
- Returning a Boolean indicating whether the operation succeeded.

### AssignTasks()

Handles task assignment by:
- Clearing the existing To-Do list.
- Iterating through the checked items.
- Adding each selected task to the To-Do ListBox.

## Key Programming Concepts

- Windows Forms application development.
- Event-driven programming.
- Event handling through button click events.
- Working with `CheckedListBox` and `ListBox`.
- Accessing checked items through `CheckedItems`.
- Iterating through collections using `for` loops.
- Input validation with `string.IsNullOrWhiteSpace()`.
- Creating reusable methods.
- Separating UI configuration from application operations.
- Customizing Windows Forms controls through properties.

## What This Is Not

This project is not a complete task management system.

It is a focused Windows Forms implementation demonstrating list controls, user interaction, event handling, and basic desktop UI customization.

---

**Language:** C#

**Framework:** Windows Forms

**Development Environment:** Visual Studio Community 
