import { RegisterModel } from "../../Business/Models/RegisterModel";
import { expect } from "chai";

describe("RegisterModel Email Validation Tests", () => {
  it("should accept a valid email format", () => {
    // Arrange
    const validEmail = "juf@example.com";
    const firstName = "Test";
    const lastName = "Teacher";
    const password = "Password123";
    const subjects = ["Wiskunde"];

    // Act & Assert
    try {
      const model = new RegisterModel(
        firstName,
        lastName,
        validEmail,
        password,
        subjects
      );
      expect(model.email).to.equal(validEmail);
    } catch (error: any) {
      expect.fail(`Valid email "${validEmail}" was rejected: ${error.message}`);
    }
  });

  it("should reject an email with double @ symbol", () => {
    // Arrange
    const invalidEmail = "meester@@school.nl";
    const firstName = "Test";
    const lastName = "Teacher";
    const password = "Password123";
    const subjects = ["Wiskunde"];

    // Act & Assert
    try {
      const model = new RegisterModel(
        firstName,
        lastName,
        invalidEmail,
        password,
        subjects
      );
      expect.fail(`Invalid email "${invalidEmail}" was accepted`);
    } catch (error: any) {
      expect(error).to.be.instanceOf(Error);
      expect(error.message).to.include("Invalid email format");
    }
  });

  it("should reject an email without @ symbol", () => {
    // Arrange
    const invalidEmail = "docent.school.com";
    const firstName = "Test";
    const lastName = "Teacher";
    const password = "Password123";
    const subjects = ["Wiskunde"];

    // Act & Assert
    try {
      const model = new RegisterModel(
        firstName,
        lastName,
        invalidEmail,
        password,
        subjects
      );
      expect.fail(`Invalid email "${invalidEmail}" was accepted`);
    } catch (error: any) {
      expect(error).to.be.instanceOf(Error);
      expect(error.message).to.include("Invalid email format");
    }
  });
});

// Add new tests for subjects array support
describe("RegisterModel Subject Validation Tests", () => {
  it("should accept an array with a single valid subject", () => {
    // Arrange
    const firstName = "Test";
    const lastName = "Teacher";
    const email = "teacher@school.com";
    const password = "Password123";
    const subjects = ["Wiskunde"];

    // Act
    const model = new RegisterModel(
      firstName,
      lastName,
      email,
      password,
      subjects
    );

    // Assert
    expect(model.subjects).to.deep.equal(subjects);
  });

  it("should accept an array with multiple valid subjects", () => {
    // Arrange
    const firstName = "Test";
    const lastName = "Teacher";
    const email = "teacher@school.com";
    const password = "Password123";
    const subjects = ["Wiskunde", "Engels", "Biologie"];

    // Act
    const model = new RegisterModel(
      firstName,
      lastName,
      email,
      password,
      subjects
    );

    // Assert
    expect(model.subjects).to.deep.equal(subjects);
    expect(model.subjects.length).to.equal(3);
  });

  it("should reject an empty array of subjects", () => {
    // Arrange
    const firstName = "Test";
    const lastName = "Teacher";
    const email = "teacher@school.com";
    const password = "Password123";
    const subjects: string[] = [];

    // Act & Assert
    try {
      const model = new RegisterModel(
        firstName,
        lastName,
        email,
        password,
        subjects
      );
      expect.fail("Empty subject array was accepted");
    } catch (error: any) {
      expect(error).to.be.instanceOf(Error);
      expect(error.message).to.include("At least one subject must be selected");
    }
  });

  it("should reject an array with invalid subjects", () => {
    // Arrange
    const firstName = "Test";
    const lastName = "Teacher";
    const email = "teacher@school.com";
    const password = "Password123";
    const subjects = ["Wiskunde", "InvalidSubject"];

    // Act & Assert
    try {
      const model = new RegisterModel(
        firstName,
        lastName,
        email,
        password,
        subjects
      );
      expect.fail("Invalid subject array was accepted");
    } catch (error: any) {
      expect(error).to.be.instanceOf(Error);
      expect(error.message).to.include(
        "Invalid subject selection: InvalidSubject"
      );
    }
  });
});
